import csv, json
from pathlib import Path
from PIL import Image, ImageDraw

root=Path(__file__).parent
rows=list(csv.DictReader((root/'exported-assets/asset-manifest.csv').open(encoding='utf-8-sig')))
images=[r for r in rows if r['type']=='Sprite']
out=root/'catalog';out.mkdir(exist_ok=True)
for start in range(0,len(images),180):
    chunk=images[start:start+180]
    sheet=Image.new('RGB',(1440,((len(chunk)+11)//12)*100),(75,75,85));d=ImageDraw.Draw(sheet)
    for i,r in enumerate(chunk):
        p=root/'exported-assets'/Path(r['path']).name
        if not p.exists():continue
        im=Image.open(p).convert('RGBA');im.thumbnail((110,78))
        x=(i%12)*120;y=(i//12)*100
        sheet.paste(im,(x+(120-im.width)//2,y),im)
        d.text((x+4,y+80),r['index']+' '+r['width']+'x'+r['height'],fill='white')
    sheet.save(out/f'sheet-{start//180}.jpg')
print('CATALOG',len(images),flush=True)
