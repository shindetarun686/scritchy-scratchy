import csv, json, shutil
from pathlib import Path

root=Path(__file__).parent
workspace=root.parent
rows=list(csv.DictReader((root/'exported-assets/asset-manifest.csv').open(encoding='utf-8-sig')))
byid={int(r['index']):r for r in rows}
dest=workspace/'ScritchyScratchyRebuild2/Assets/Resources/GameArt';dest.mkdir(parents=True,exist_ok=True)
selected={'logo':39103,'desk':39091,'glow':39100,'discord':39088,'phone-base':39429,'phone-top':39484,'phone-dial':39458,'gear':39457,'coin':39388,'plate':13738,'sponge':8646,'dayjob-food':10963,'dayjob':774,'quickcash':39337,'mini':39514,'apple':39544,'twowin':39359,'snake':39468,'ticket':10875,'halloween':758,'bank':15871,'turtle':39439,'bomb':39453,'final':13052,'bot':15142,'clover':5116}
mapping=[]
for name,index in selected.items():
    row=byid[index];p=root/'exported-assets'/Path(row['path']).name
    shutil.copyfile(p,dest/(name+'.png'))
    mapping.append(dict(key=name,index=index,source=row['source'],file=p.name))
(root/'game-art-map.json').write_text(json.dumps(mapping,indent=2),encoding='utf8')
print('COPIED',len(mapping),flush=True)

recovered=root/'recovered-data'
shutil.copyfile(recovered/'3.ttf',dest/'pixel-font.ttf')
audio=dest.parent/'GameAudio';audio.mkdir(exist_ok=True)
tracks={'dayjob-intro':'scene-audio-37-Day Job Intro.wav','dayjob-loop':'scene-audio-34-Day Job Loop.wav','button-click':'audio-1-buttonClick1.wav','cashout':'audio-1-cashOut.wav','scratch-loop':'audio-1-WhiteNoise1.wav','buy':'audio-1-buy.wav','error':'audio-1-error.wav'}
for key,file in tracks.items():shutil.copyfile(recovered/file,audio/(key+'.wav'))
print('MEDIA',len(tracks),'audio clips and original font',flush=True)
