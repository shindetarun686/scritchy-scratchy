"""Inspect, sideload and exercise the reconstruction on an already running emulator.

Uses its separate package; never replaces or clears the original game's data.
"""
import argparse,io,json,os,re,subprocess,time
from pathlib import Path
from PIL import Image,ImageStat

root=Path(__file__).resolve().parent.parent
toolchain=root/'rea-analysis/toolchain/android'
adb=toolchain/'SDK/platform-tools/adb.exe'
build_tools=toolchain/'SDK/build-tools/36.0.0'
apk=root/'ScritchyScratchyRebuild2/Builds/ScritchyRecreation.apk'
out=root/'rea-analysis/android-check';out.mkdir(exist_ok=True)
package='local.reconstruction.scritchy'
env=dict(os.environ,JAVA_HOME=str(toolchain/'OpenJDK'))
parser=argparse.ArgumentParser();parser.add_argument('--installed',action='store_true',help='Retry runtime checks on the already inspected and installed APK')
args=parser.parse_args()

def run(args,**kwargs):
    result=subprocess.run([str(x) for x in args],capture_output=True,env=env,**kwargs)
    if result.returncode:
        print(result.stdout.decode(errors='replace'),result.stderr.decode(errors='replace'),flush=True)
    result.check_returncode();return result

badging=run([build_tools/'aapt.exe','dump','badging',apk]).stdout.decode(errors='replace')
assert "package: name='"+package+"'" in badging
activity=re.search(r"launchable-activity: name='([^']+)'",badging).group(1)
(out/'package-badging.txt').write_text(badging)
if not args.installed:
    signature=run([toolchain/'OpenJDK/bin/java.exe','-jar',build_tools/'lib/apksigner.jar','verify','--verbose',apk]).stdout.decode(errors='replace')
    (out/'signature-verification.txt').write_text(signature)
    print('APK_PACKAGE_AND_SIGNATURE_VALID',apk.stat().st_size,flush=True)
run([adb,'-P','5038','connect','127.0.0.1:5555'])
devices=run([adb,'-P','5038','devices']).stdout.decode();assert '127.0.0.1:5555\tdevice' in devices,devices

def device(*args):return run([adb,'-P','5038','-s','127.0.0.1:5555',*args])
if not args.installed:
    result=device('install','-r',apk).stdout.decode();assert 'Success' in result,result
    print('APK_INSTALLED',package,flush=True)
device('shell','am','force-stop',package)
started=device('shell','am','start','-W','-n',package+'/'+activity).stdout.decode()
assert 'Error:' not in started,started
for attempt in range(30):
    result=subprocess.run([str(adb),'-P','5038','-s','127.0.0.1:5555','shell','pidof',package],capture_output=True)
    pid=result.stdout.decode().strip()
    if pid:break
    time.sleep(1)
else:raise AssertionError('Android process missing')

def logs():return device('logcat','-d','--pid='+pid,'-v','brief','Unity:I','*:S').stdout.decode(errors='replace')
for attempt in range(90):
    log=logs()
    if 'RECREATION_READY' in log:break
    time.sleep(1)
else:raise AssertionError('Player did not become ready; inspect emulator logcat')
ready=re.findall(r'RECREATION_READY coins=(\d+) pending=(\d+) completed=(\d+)',log)[-1]
assert ready==('1','0','0'),'UI test expects a new reconstruction save; existing progress was preserved: '+str(ready)

def capture(name):
    image=device('exec-out','screencap','-p').stdout
    assert image.startswith(b'\x89PNG'),image[:100]
    (out/(name+'.png')).write_bytes(image)

# Awake logs readiness before the first visible frame has necessarily arrived.
for attempt in range(60):
    frame=device('exec-out','screencap','-p').stdout
    sample=Image.open(io.BytesIO(frame)).convert('RGB').resize((64,36))
    if max(ImageStat.Stat(sample).stddev)>10:break
    time.sleep(1)
else:raise AssertionError('Android framebuffer remained blank after initialization')
time.sleep(1)

size=device('shell','wm','size').stdout.decode()
width,height=map(int,re.findall(r'(\d+)x(\d+)',size)[-1])
if width<height:width,height=height,width
scale=min(width/1600,height/900);ox=(width-1600*scale)/2;oy=(height-900*scale)/2
def point(x,y):return str(round(ox+x*scale)),str(round(oy+y*scale))
def tap(x,y):device('shell','input','tap',*point(x,y));time.sleep(.8)
capture('01-menu');tap(800,493);capture('02-desk');tap(150,225);capture('03-bought')
for row in range(15):
    left,right=(407,627) if row%2==0 else (627,407)
    device('shell','input','swipe',*point(left,394+row*15),*point(right,394+row*15),'300')
capture('04-scratched');tap(515,657);capture('05-collected')
log=logs();(out/'player-logcat.txt').write_text(log)
assert 'RECREATION_SAVED coins=2 pending=0 completed=1' in log,'Buy/scratch/cashout result missing'
report={'passed':True,'package':package,'activity':activity,'apk_bytes':apk.stat().st_size,'screen':[width,height],
        'checks':['APK package and signature valid','installed separately from original','player initialized','buy, touch scratch and collect produced coins=2 pending=0 completed=1']}
(out/'verification.json').write_text(json.dumps(report,indent=2));print(json.dumps(report),flush=True)
