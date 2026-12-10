"""Read early-ticket prefab structure with recovered, header-checked layouts."""
import json,hashlib,gc
from pathlib import Path
import UnityPy
from UnityPy.helpers.TypeTreeNode import TypeTreeNode
root=Path(__file__).parent;out=root/'rules-recovery'
all_ticket_ids=[x['id'].encode() for x in json.loads((root.parent/'ScritchyScratchyRebuild2/Assets/Resources/OriginalRules/TicketData.json').read_text(encoding='utf-8'))['items']]
schema=json.loads((out/'schema-probe.json').read_text())['schemas']
inventory=json.loads((root/'recovered-data/objects-deduplicated.json').read_text())
scripts={x['id']:x['data'] for x in inventory if x['type']=='MonoScript' and x['bundle'].startswith('globalgamemanagers')}
nodes={}
for name in ['Ticket','SymbolSlot']:
    items=schema[name]['nodes']
    for item in items:
        if item['m_Level']==1 and item['m_Name']=='m_Enabled':item['m_MetaFlag']|=16384
    nodes[name]=TypeTreeNode.from_list([TypeTreeNode(n['m_Level'],n['m_Type'],n['m_Name'],0,0,m_MetaFlag=n['m_MetaFlag']) for n in items])
records=[];errors=[]
for path in (root/'unity-data').iterdir():
    if not path.is_file() or len(path.name)!=32 or path.stat().st_size>1572864:continue
    payload=path.read_bytes()
    if not any(name in payload for name in all_ticket_ids):continue
    try:
        env=UnityPy.load(str(path)); objects={o.path_id:o for o in env.objects}
        for obj in env.objects:
            if obj.type.name!='MonoBehaviour':continue
            base=obj.read_typetree(check_read=False);script=base.get('m_Script',{});name=scripts.get(script.get('m_PathID'),{}).get('m_ClassName')
            if name not in nodes:continue
            tree=obj.read_typetree(nodes[name]);assert tree['m_Script']==script,'Script header mismatch'
            record={'file':path.name,'source_sha256':hashlib.sha256(payload).hexdigest(),'path_id':obj.path_id,'class':name,'data':tree,'header_verified':True}
            if name=='Ticket':
                children=[]
                for other in env.objects:
                    if other.type.name in ('GameObject','Transform','RectTransform','SpriteRenderer'):
                        children.append({'path_id':other.path_id,'class':other.type.name,'data':other.read_typetree()})
                record['scene_objects']=children
                print('TICKET',path.name,obj.path_id,tree.get('id'),list(tree.keys()),flush=True)
            records.append(record)
        del env;gc.collect()
    except Exception as ex:errors.append({'file':path.name,'error':str(ex)})
(out/'all-ticket-prefabs.json').write_text(json.dumps({'records':records,'errors':errors},indent=2))
print('DONE',len(records),'errors',len(errors),flush=True)
