"""Read shipped Unity object names and scriptable data without executing APK code."""
from pathlib import Path
import json
import UnityPy

root=Path(__file__).parent
out=root/'recovered-data';out.mkdir(exist_ok=True)
records=[];errors=[]
for path in (root/'unity-data').iterdir():
    if not path.is_file() or path.suffix in ('.resS','.resource','.config','.json'):continue
    if '.split' in path.name and not path.name.endswith('.split0'):continue
    try:
        env=UnityPy.load(str(path))
        for obj in env.objects:
            if obj.type.name not in ('MonoBehaviour','MonoScript','Font','AudioClip','Sprite','Texture2D'):continue
            try:
                tree=obj.read_typetree()
                name=tree.get('m_Name','')
                if obj.type.name in ('MonoBehaviour','MonoScript'):
                    records.append(dict(bundle=path.name,id=obj.path_id,type=obj.type.name,name=name,data=tree))
                elif name:
                    records.append(dict(bundle=path.name,id=obj.path_id,type=obj.type.name,name=name))
                if obj.type.name=='Font':
                    data=obj.read();raw=bytes(data.m_FontData)
                    if raw:(out/(str(obj.path_id)+'.ttf')).write_bytes(raw)
                if obj.type.name=='AudioClip':
                    data=obj.read()
                    for key,raw in data.samples.items():
                        dest=out/('audio-'+str(obj.path_id)+'-'+Path(key).name)
                        dest.write_bytes(raw)
            except Exception as e:
                errors.append(dict(bundle=path.name,id=obj.path_id,type=obj.type.name,error=str(e)[:150]))
        print(path.name,len(records),flush=True)
    except Exception as e:errors.append(dict(bundle=path.name,error=str(e)[:150]))
    temp=out/'objects-next.json';temp.write_text(json.dumps(records,default=str),encoding='utf8');temp.replace(out/'objects.json')
    temp=out/'errors-next.json';temp.write_text(json.dumps(errors),encoding='utf8');temp.replace(out/'errors.json')
print('DONE',len(records),len(errors),flush=True)
