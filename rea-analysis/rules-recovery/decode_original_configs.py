"""Static read only: recover shipped TextAssets and gameplay serialized component values."""
import json,hashlib,re,struct,gc,sys
from pathlib import Path
import UnityPy
from UnityPy.helpers.TypeTreeNode import TypeTreeNode

out=Path(__file__).parent; root=out.parent; assetroot=root/'unity-data'
schemas=json.loads((out/'schema-probe.json').read_text(encoding='utf8'))['schemas']
nodes={k:TypeTreeNode.from_list([TypeTreeNode(n['m_Level'],n['m_Type'],n['m_Name'],0,0,m_MetaFlag=(16384 if n['m_Name']=='m_Enabled' and n['m_Level']==1 else n['m_MetaFlag'])) for n in v['nodes']]) for k,v in schemas.items()}
inventory=json.loads((root/'recovered-data'/'objects-deduplicated.json').read_text(encoding='utf8'))
scripts={x['id']:x['data'] for x in inventory if x['type']=='MonoScript' and x['bundle'].startswith('globalgamemanagers')}
targets={'StaticData','ProgressionManager','TicketProgressionManager','TicketShop','UpgradeShop','UpgradeEffects','SpecialUpgrades','GameManager','Player','PlayerScratchTool','PerkManager','PrestigeManager','TheMachine','ScratchBot','SubscriptionBot','Phone','LoanGroup','LoanPanel','SuperJackpotManager','Ticket','SymbolSlot','ChallengeManager','OnboardingManager','LuckyBags','Shuffle','NightMarket','PlayerWallet'}
records=[]; texts=[]; errors=[]; sources=[]; rawdir=out/'text-assets';rawdir.mkdir(exist_ok=True)
paths=[assetroot/n for n in sys.argv[1:]] if len(sys.argv)>1 else sorted(assetroot.iterdir())
for path in paths:
    print('LOAD',path.name,flush=True)
    if not path.is_file() or path.suffix in ('.resS','.resource','.config','.json','.xml','.txt'):continue
    if '.split' in path.name and not path.name.endswith('.split0'):continue
    try:
        env=UnityPy.load(str(path)); selected=False
        for obj in env.objects:
            if obj.type.name not in ('MonoBehaviour','TextAsset'):continue
            try:
                raw=obj.get_raw_data()
                base={'file':path.name,'serialized_file':obj.assets_file.name,'path_id':obj.path_id,'unity_class':obj.type.name,'byte_start':obj.byte_start,'byte_size':obj.byte_size,'raw_sha256':hashlib.sha256(raw).hexdigest()}
                if obj.type.name=='TextAsset':
                    tree=obj.read_typetree(); text=tree.get('m_Script',''); name=tree.get('m_Name','')
                    payload=text.encode('utf8',errors='surrogateescape') if isinstance(text,str) else bytes(text)
                    suffix='.json' if payload.lstrip().startswith((b'[',b'{')) else '.txt'
                    safe=re.sub(r'[^A-Za-z0-9_.-]+','_',name)
                    dest=rawdir/(path.name+'__'+str(obj.path_id)+'__'+safe+suffix)
                    dest.write_bytes(payload)
                    base.update(name=name,payload_path=str(dest.relative_to(out)),payload_sha256=hashlib.sha256(payload).hexdigest(),payload_bytes=len(payload))
                    try:base['parsed']=json.loads(payload)
                    except Exception:pass
                    texts.append(base);selected=True
                    print('TEXT',path.name,obj.path_id,name,len(payload),flush=True)
                else:
                    tree=obj.read_typetree(check_read=False)
                    script=tree.get('m_Script',{}); scriptdata=scripts.get(script.get('m_PathID'),{})
                    classname=scriptdata.get('m_ClassName',''); namespace=scriptdata.get('m_Namespace',''); full=(namespace+'.' if namespace else '')+classname
                    if full not in targets: continue
                    base.update(class_name=full,script=script,script_metadata=scriptdata)
                    try:
                        base['data']=obj.read_typetree(nodes[full])
                        assert base['data']['m_Script']==tree['m_Script'],'decoded script header differs from baseline'
                        assert base['data']['m_GameObject']==tree['m_GameObject'],'decoded object header differs from baseline'
                        assert base['data']['m_Name']==tree['m_Name'],'decoded name differs from baseline'
                        base['decode_status']='full-object-size-and-header-verified'
                    except Exception as e:
                        base['decode_status']='failed';base['error']=str(e);base['raw_hex']=raw.hex()
                        try:base['partial_data']=obj.read_typetree(nodes[full],check_read=False)
                        except Exception as e2:base['partial_error']=str(e2)
                    base['externals']=[x.path for x in obj.assets_file.externals]
                    records.append(base);selected=True
                    print('CONFIG',path.name,obj.path_id,full,base['decode_status'],flush=True)
            except Exception as e: errors.append({'file':path.name,'path_id':obj.path_id,'unity_class':obj.type.name,'error':str(e)})
        if selected:
            parts=[path]
            if path.name.endswith('.split0'):
                prefix=path.name[:-1];parts=sorted(assetroot.glob(prefix+'*'),key=lambda p:int(p.name.rsplit('.split',1)[1]))
            sha=hashlib.sha256()
            for p in parts:
                with p.open('rb') as f:
                    for block in iter(lambda:f.read(1024*1024),b''):sha.update(block)
            sources.append({'file':path.name,'parts':[p.name for p in parts],'combined_sha256':sha.hexdigest(),'combined_bytes':sum(p.stat().st_size for p in parts)})
        del env;gc.collect()
    except Exception as e:errors.append({'file':path.name,'error':str(e)})
    for name,value in [('serialized-components',records),('text-assets',texts),('asset-source-hashes',sources),('decode-errors',errors)]:
        (out/(name+'.json')).write_text(json.dumps(value,indent=2,ensure_ascii=False),encoding='utf8')
print('DONE',len(records),len(texts),len(errors),flush=True)
