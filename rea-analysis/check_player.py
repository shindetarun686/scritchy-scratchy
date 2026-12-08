"""Capture only the reconstructed player's client area; optionally exercise UI."""
import argparse,ctypes,time,json
from pathlib import Path
from ctypes import wintypes
from PIL import ImageGrab

parser=argparse.ArgumentParser();parser.add_argument('--exercise',action='store_true');args=parser.parse_args()
user=ctypes.windll.user32;user.SetProcessDPIAware()
user.FindWindowW.argtypes=[wintypes.LPCWSTR,wintypes.LPCWSTR];user.FindWindowW.restype=wintypes.HWND
log=Path(__file__).parent.parent/'ScritchyScratchyRebuild2/Logs/player-smoke.log'
for attempt in range(60):
    if log.exists() and 'RECREATION_READY' in log.read_text(encoding='utf8',errors='replace'):break
    if attempt%10==0:print('Waiting for player initialization',flush=True)
    time.sleep(1)
else:raise SystemExit('Player did not report ready; inspect player-smoke.log')
window=user.FindWindowW('UnityWndClass','Scritchy Recreation')
if not window:raise SystemExit('Reconstruction player window not found')
user.GetForegroundWindow.restype=wintypes.HWND
user.GetWindowThreadProcessId.argtypes=[wintypes.HWND,ctypes.c_void_p]
user.ShowWindow(window,9)
foreground=user.GetForegroundWindow()
current=ctypes.windll.kernel32.GetCurrentThreadId()
other=user.GetWindowThreadProcessId(foreground,None)
attached=other!=current and user.AttachThreadInput(current,other,True)
try:
    user.BringWindowToTop(window);user.SetForegroundWindow(window)
finally:
    if attached:user.AttachThreadInput(current,other,False)
time.sleep(1)
def require_foreground():
    if user.GetForegroundWindow()!=window:
        foreground=user.GetForegroundWindow()
        other=user.GetWindowThreadProcessId(foreground,None)
        attached=other!=current and user.AttachThreadInput(current,other,True)
        try:
            user.BringWindowToTop(window);user.SetForegroundWindow(window)
        finally:
            if attached:user.AttachThreadInput(current,other,False)
        time.sleep(.25)
        if user.GetForegroundWindow()!=window:
            raise SystemExit('Game is not foreground; refusing to click another application')
require_foreground()
rect=wintypes.RECT();user.GetClientRect(window,ctypes.byref(rect));origin=wintypes.POINT(0,0);user.ClientToScreen(window,ctypes.byref(origin))
scale=min(rect.right/1600,rect.bottom/900);ox=(rect.right-1600*scale)/2;oy=(rect.bottom-900*scale)/2
out=Path(__file__).parent/'player-check';out.mkdir(exist_ok=True)
def capture(name):
    require_foreground()
    ImageGrab.grab(bbox=(origin.x,origin.y,origin.x+rect.right,origin.y+rect.bottom)).save(out/(name+'.png'))
    print('CAPTURE',name,flush=True)
def move(x,y):
    require_foreground()
    user.SetCursorPos(round(origin.x+ox+x*scale),round(origin.y+oy+y*scale))
def click(x,y):
    move(x,y);user.mouse_event(2,0,0,0,0);time.sleep(.12);user.mouse_event(4,0,0,0,0);time.sleep(.8)
capture('01-menu')
if args.exercise:
    click(800,493);capture('02-desk')
    click(150,225);capture('03-bought')
    move(407,394);user.mouse_event(2,0,0,0,0)
    for row in range(15):
        y=394+row*15
        for step in range(23):
            x=407+(step if row%2==0 else 22-step)*10
            move(x,y);time.sleep(.035)
    user.mouse_event(4,0,0,0,0);time.sleep(.8);capture('04-scratched')
    click(515,657);capture('05-collected')
    click(1420,770);capture('06-back-menu')
print(json.dumps({'client_width':rect.right,'client_height':rect.bottom,'scale':scale,'directory':str(out)}),flush=True)
