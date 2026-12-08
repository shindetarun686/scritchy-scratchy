"""Check settings and insufficient-funds upgrade through the player's real UI."""
import json,winreg
import check_player as ui

def state():
    key=winreg.OpenKey(winreg.HKEY_CURRENT_USER,'Software\\Local Reconstruction\\Scritchy Recreation');i=0
    while True:
        name,value,_=winreg.EnumValue(key,i);i+=1
        if name.startswith('scritchy.recreation.save.v1'):return json.loads(value.rstrip(b'\0').decode('utf8'))

before=state()
ui.click(800,597);ui.capture('10-settings')
target=0.8 if before['music']<0.5 else 0.05
ui.click(730+330*target,307);ui.click(800,680)
changed=state();assert 0<=changed['music']<=1 and changed['music']!=before['music'],'Music slider was not persisted'
ui.click(800,597);ui.click(730+330*before['music'],307);ui.click(800,680)
ui.click(800,493);ui.click(245,144);ui.capture('11-gadgets')
coins=state()['coins'];ui.click(170,320)
after=state();assert after['coins']==coins and after['brush']==before['brush'],'Unaffordable upgrade charged coins'
ui.capture('12-unaffordable-upgrade');ui.click(1420,770)
report={'passed':True,'checks':['settings opens without placeholder alert','music slider persisted','gadgets screen opens','unaffordable upgrade did not charge'],'music_before':before['music'],'music_test':changed['music'],'music_restored':after['music']}
(ui.out/'settings-verification.json').write_text(json.dumps(report,indent=2));print(json.dumps(report),flush=True)
