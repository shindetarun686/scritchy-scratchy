"""Exercise purchases, desk limits, partial scratches and restart persistence.

Uses the actual Windows player's UI and its persisted PlayerPrefs, not a mock.
Requires the development player to be running at its main menu.
"""
import json,time,winreg,ctypes,subprocess
from pathlib import Path
import check_player as ui

root=Path(__file__).parent.parent
def state():
    key=winreg.OpenKey(winreg.HKEY_CURRENT_USER,'Software\\Local Reconstruction\\Scritchy Recreation')
    i=0
    while True:
        try:name,value,_=winreg.EnumValue(key,i);i+=1
        except OSError:raise AssertionError('Save key missing')
        if name.startswith('scritchy.recreation.save.v1'):
            if isinstance(value,bytes):value=value.rstrip(b'\0').decode('utf8')
            return json.loads(value)
def sweep(rows):
    ui.move(407,394);ui.user.mouse_event(2,0,0,0,0)
    for row in range(rows):
        for step in range(23):
            ui.move(407+(step if row%2==0 else 22-step)*10,394+row*15);time.sleep(.035)
    ui.user.mouse_event(4,0,0,0,0);time.sleep(.8)

before=state();assert before['coins']>=4 and not before['tickets'],'Need empty desk and at least $4 for capacity test'
ui.click(800,493)
for _ in range(3):ui.click(150,225)
filled=state();assert len(filled['tickets'])==3 and filled['coins']==before['coins']-3
ui.click(150,225)
blocked=state();assert len(blocked['tickets'])==3 and blocked['coins']==filled['coins'],'Full desk charged another ticket'
sweep(4)
ui.click(1420,770)
partial=state();ticket=partial['tickets'][0]
assert not ticket['completed'] and '1' in ticket['scratched'] and '0' in ticket['scratched'],'Partial scratch was not saved'
ui.capture('07-partial-saved-menu')
(ui.out/'partial-state.json').write_text(json.dumps(partial,indent=2))
ui.user.PostMessageW(ui.window,0x0010,0,0)
time.sleep(3)
exe=root/'ScritchyScratchyRebuild2/Builds/Windows/ScritchyRecreation.exe'
log=root/'ScritchyScratchyRebuild2/Logs/player-reload.log'
player=subprocess.Popen([str(exe),'-screen-fullscreen','0','-screen-width','1280','-screen-height','720','-logFile',str(log)])
for attempt in range(60):
    if log.exists() and 'RECREATION_READY' in log.read_text(errors='replace'):break
    time.sleep(1)
else:raise AssertionError('Reloaded player did not become ready')
ui.window=ui.user.FindWindowW('UnityWndClass','Scritchy Recreation')
assert ui.window,'Reloaded window missing'
ui.user.SetForegroundWindow(ui.window);time.sleep(1)
ui.user.GetClientRect(ui.window,ctypes.byref(ui.rect));ui.user.ClientToScreen(ui.window,ctypes.byref(ui.origin))
# ClientToScreen expects a client-origin point each time.
ui.origin.x=0;ui.origin.y=0;ui.user.ClientToScreen(ui.window,ctypes.byref(ui.origin))
ui.click(800,493);ui.capture('08-partial-restored')
restored=state();assert restored==partial,'Persisted game state changed across restart'
sweep(15)
ui.click(515,657)
paid=state();assert len(paid['tickets'])==2 and paid['coins']==restored['coins']+ticket['reward']
ui.capture('09-restored-ticket-collected')
ui.click(1420,770)
report={'passed':True,'checks':['full desk blocks purchase without charge','partial scratch persisted','restart restored wallet and pending tickets','restored ticket completed and paid once'],'before':{'coins':before['coins'],'completed':before['completed']},'after':{'coins':paid['coins'],'completed':paid['completed'],'pending':len(paid['tickets'])}}
(ui.out/'progress-verification.json').write_text(json.dumps(report,indent=2))
print(json.dumps(report),flush=True)
