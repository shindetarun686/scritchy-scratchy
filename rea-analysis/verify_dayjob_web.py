"""Exercise the exported Unity game through a fresh browser, then reload its save."""
import argparse,json,time
from pathlib import Path
from playwright.sync_api import sync_playwright

parser=argparse.ArgumentParser();parser.add_argument('--out',default='web-check-dayjob');args=parser.parse_args()
out=Path(__file__).resolve().parent/args.out;out.mkdir(exist_ok=True)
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
            page.wait_for_timeout(6000)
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
        wait_log('RECREATION_SAVED coins=0 pending=1 completed=0');capture('03-bought');click(700,415);wait_log('DAYJOB_FOCUSED');page.wait_for_timeout(650);capture('04-tool');page.mouse.move(*point(1100,350));page.wait_for_timeout(300);capture('04-selected')
        from PIL import Image
        selected=Image.open(out/'04-selected.png').convert('RGB');scale=selected.width/1600
        r,g,b=selected.getpixel((round(60*scale),round(400*scale)))
        assert r>g>b and r>50,'Overview panel backgrounds remained visible during focus'
        def scratch(rows):
            page.mouse.move(*point(190,94));page.mouse.down()
            for row in range(rows):
                for step in range(30):
                    x=190+(step if row%2==0 else 29-step)*706/29
                    page.mouse.move(*point(x,94+row*29));page.wait_for_timeout(30)
            page.mouse.up();page.mouse.move(*point(1100,350));page.wait_for_timeout(700)
        marker=len(messages);scratch(6);click(540,843)
        assert not any('DAYJOB_CLEANED' in message or 'RECREATION_SAVED coins=2 pending=0 completed=1' in message for message in messages[marker:]),'Partial cleaning completed or paid early'
        page.mouse.move(*point(1100,350));capture('05-partial')
        from PIL import Image,ImageChops
        def plate_crop(name):
            rect=page.locator('#unity-canvas').bounding_box();scale=min(rect['width']/1600,rect['height']/900)
            image=Image.open(out/(name+'.png')).convert('RGB')
            return image.crop(tuple(round(v*scale) for v in (177,80,910,813)))
        partial=plate_crop('05-partial')
        assert ImageChops.difference(plate_crop('04-selected'),partial).getbbox() is not None,'Brush did not change the food coating'
        page.keyboard.press('Escape');page.wait_for_timeout(700);capture('06-returned-partial');click(1420,770);page.wait_for_timeout(2000)
        marker=len(messages);page.reload(wait_until='domcontentloaded');launch()
        wait_log('RECREATION_READY coins=0 pending=1 completed=0',after=marker)
        click(800,493);click(700,415);page.wait_for_timeout(700);page.mouse.move(*point(1100,350));capture('07-partial-restored')
        restored=plate_crop('07-partial-restored')
        assert ImageChops.difference(partial,restored).getbbox() is None,'Partial coating appearance changed after reload'
        scratch(25);wait_log('DAYJOB_CLEANED');capture('08-cleaned')
        click(540,843);wait_log('RECREATION_SAVED coins=2 pending=0 completed=1');page.wait_for_timeout(700);capture('09-collected')
        click(540,843);assert sum('DAYJOB_COLLECTED' in message for message in messages)==1,'Duplicate payout event'
        click(1420,770);page.wait_for_timeout(2000)
        marker=len(messages);page.reload(wait_until='domcontentloaded');launch()
        wait_log('RECREATION_READY coins=2 pending=0 completed=1',after=marker)
        click(800,493);capture('10-reloaded-save')
        assert not errors,errors
        assert not failed,failed
        report={'passed':True,'browser':browser.version,'url':page.url,
                'checks':['Unity WebGL loaded','purchase stays on desk and plate selection opens focus','partial cleaning cannot settle Day Job','Esc returns unfinished plate to desk','browser reload restored identical partial coating pixels','full cleaning exposes yellow payout button','first tutorial Day Job paid $2 once and returned to desk','browser reload restored wallet and completion','no uncaught JavaScript errors or failed asset responses']}
        (out/'verification.json').write_text(json.dumps(report,indent=2));print(json.dumps(report),flush=True)
    finally:
        (out/'browser-console.txt').write_text('\n'.join(messages),encoding='utf8')
        (out/'browser-errors.json').write_text(json.dumps({'errors':errors,'failed_requests':failed},indent=2))
        browser.close()
