"""Finish font/audio export from scene files skipped by the stopped inventory."""
from pathlib import Path
import json
import UnityPy

root=Path(__file__).parent
out=root/'recovered-data';out.mkdir(exist_ok=True)
records=[]
for path in sorted((root/'unity-data').glob('sharedassets*.assets.split0')):
    print('LOAD',path.name,flush=True)
    env=UnityPy.load(str(path))
    for obj in env.objects:
        if obj.type.name not in ('Font','AudioClip'):continue
        try:
            data=obj.read();name=data.m_Name
            if obj.type.name=='Font':
                raw=bytes(data.m_FontData)
                if raw:
                    dest=out/(name+'.ttf');dest.write_bytes(raw)
                    records.append({'name':name,'type':'Font','path':dest.name,'source':path.name,'id':obj.path_id})
            else:
                samples=data.samples
                for key,raw in samples.items():
                    dest=out/('scene-audio-'+str(obj.path_id)+'-'+Path(key).name)
                    dest.write_bytes(raw)
                    records.append({'name':name,'type':'AudioClip','path':dest.name,'source':path.name,'id':obj.path_id})
                print('AUDIO',name,len(samples),flush=True)
        except Exception as exc:
            records.append({'id':obj.path_id,'source':path.name,'error':str(exc)})
    (out/'scene-audio-manifest.json').write_text(json.dumps(records,indent=2),encoding='utf8')
print('DONE',len(records),flush=True)
