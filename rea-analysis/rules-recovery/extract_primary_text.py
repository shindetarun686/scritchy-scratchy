from pathlib import Path
import UnityPy,json,hashlib,re
out=Path(__file__).parent; src=out.parent/'unity-data'; records=[]
for name in ['globalgamemanagers.assets.split0','sharedassets0.assets.split0','sharedassets1.assets.split0','sharedassets2.assets.split0','level1.split0','level2']:
 print('LOAD',name,flush=True)
 env=UnityPy.load(str(src/name))
 for o in env.objects:
  if o.type.name!='TextAsset':continue
  t=o.read_typetree();s=t.get('m_Script','');p=s.encode('utf8',errors='surrogateescape') if isinstance(s,str) else bytes(s);n=t.get('m_Name','');dest=out/'text-assets'/(name+'__'+str(o.path_id)+'__'+re.sub(r'[^A-Za-z0-9_.-]+','_',n)+'.json');dest.parent.mkdir(exist_ok=True);dest.write_bytes(p)
  r={'file':name,'serialized_file':o.assets_file.name,'path_id':o.path_id,'unity_class':'TextAsset','name':n,'byte_start':o.byte_start,'byte_size':o.byte_size,'raw_sha256':hashlib.sha256(o.get_raw_data()).hexdigest(),'payload_path':str(dest.relative_to(out)),'payload_sha256':hashlib.sha256(p).hexdigest()}
  try:r['parsed']=json.loads(p)
  except Exception:pass
  records.append(r);print('TEXT',name,o.path_id,n,len(p),flush=True)
 (out/'primary-text-assets.json').write_text(json.dumps(records,indent=2,ensure_ascii=False),encoding='utf8')
