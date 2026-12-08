"""Exercise the exported Unity game through a fresh browser, then reload its save."""
import json,time
from pathlib import Path
from playwright.sync_api import sync_playwright

out=Path(__file__).resolve().parent/'web-check';out.mkdir(exist_ok=True)
messages=[];errors=[];failed=[]
with sync_playwright() as playwright:
    browser=playwright.chromium.launch(channel='msedge',headless=True,args=['--use-angle=swiftshader','--enable-unsafe-swiftshader'])
    try:
        context=browser.new_context(viewport={'width':1366,'height':900},device_scale_factor=1)
        page=context.new_page()
        def console(entry):
            messages.append(entry.text)
            if entry.type=='error':errors.append(entry.text)
        page.on('console',console)
        page.on('pageerror',lambda error:errors.append(str(error)))
        page.on('response',lambda response:failed.append([response.status,response.url]) if response.status>=400 and 'favicon.ico' not in response.url else None)
        def wait_log(text,after=0,timeout=45):
            deadline=time.monotonic()+timeout
            while time.monotonic()<deadline:
                if any(text in message for message in messages[after:]):return
                page.wait_for_timeout(250)
            raise AssertionError('Missing runtime evidence: '+text)
        def launch():
            page.get_by_role('button',name='Play web demo',exact=True).click()
            page.wait_for_function("window.scritchyGame && document.getElementById('gate').hidden",timeout=300000)
            page.wait_for_timeout(1500)
        def capture(name):
            page.locator('#unity-canvas').screenshot(path=str(out/(name+'.png')))
            print('CAPTURE',name,flush=True)
        def point(x,y):
            rect=page.locator('#unity-canvas').bounding_box();scale=min(rect['width']/1600,rect['height']/900)
            return rect['x']+(rect['width']-1600*scale)/2+x*scale,rect['y']+(rect['height']-900*scale)/2+y*scale
        def click(x,y):page.mouse.click(*point(x,y),delay=100);page.wait_for_timeout(400)
        response=page.goto('http://127.0.0.1:8765/',wait_until='domcontentloaded');assert response.status==200
        print('LOADING_BROWSER_GAME',browser.version,flush=True)
        launch();wait_log('RECREATION_READY coins=1 pending=0 completed=0');capture('01-menu')
        click(800,493);capture('02-desk');click(150,225)
        wait_log('RECREATION_SAVED coins=0 pending=1 completed=0');capture('03-bought')
        page.mouse.move(*point(407,394));page.mouse.down()
        for row in range(15):
            for step in range(25):
                x=407+(step if row%2==0 else 24-step)*220/24
                page.mouse.move(*point(x,394+row*15));page.wait_for_timeout(25)
        page.mouse.up();page.wait_for_timeout(500);capture('04-scratched')
        click(515,657);wait_log('RECREATION_SAVED coins=2 pending=0 completed=1');capture('05-collected')
        click(1420,770);page.wait_for_timeout(2000)
        marker=len(messages);page.reload(wait_until='domcontentloaded');launch()
        wait_log('RECREATION_READY coins=2 pending=0 completed=1',after=marker)
        click(800,493);capture('06-reloaded-save')
        assert not errors,errors
        assert not failed,failed
        report={'passed':True,'browser':browser.version,'url':page.url,
                'checks':['Unity WebGL loaded','buy, mouse scratch and collect paid $2','browser reload restored wallet and completion','no uncaught JavaScript errors or failed asset responses']}
        (out/'verification.json').write_text(json.dumps(report,indent=2));print(json.dumps(report),flush=True)
    finally:
        (out/'browser-console.txt').write_text('\n'.join(messages),encoding='utf8')
        (out/'browser-errors.json').write_text(json.dumps({'errors':errors,'failed_requests':failed},indent=2))
        browser.close()
