import json,hashlib,zipfile
from pathlib import Path
out=Path(__file__).parent;root=out.parent
load=lambda name:json.loads((out/name).read_text(encoding='utf8'))
texts=load('primary-text-assets.json');data={x['name']:x.get('parsed') for x in texts};components=load('serialized-components.json');snapshot=load('source-snapshot.json')
summary={'scope':'Serialized config in user-supplied unlocked APK. Runtime formulas and random draw algorithm remain unestablished by these data alone.',
'apk_sha256':snapshot['apk_sha256'],
'counts':{k:len(v) for k,v in data.items() if v is not None},
'static_data_references':[x for x in components if x['class_name']=='StaticData'],
'day_job':{'ticket':data['TicketData']['Day Job'],'symbols':{k:v for k,v in data['SymbolData'].items() if v.get('ticketID')=='Day Job'}},
'catalog_order':[{'id':v['id'],'catalog':v['catalog'],'price':v['price'],'hardness':v['hardness'],'baseLuck':v['baseLuck']} for v in data['TicketData'].values()],
'early_upgrades':{k:v for k,v in data['UpgradeData'].items() if k in ['Scratch Luck','Scratch Size_Base Coin','Tin Coin','The Machine','Scratch Bot','Scratch Bot Speed','Scratch Bot Capacity','Scratch Bot Strength']},
'progression':data['ProgressionGoalData'],'source_verification':[]}
with zipfile.ZipFile(snapshot['apk']) as z:
 for source in load('asset-source-hashes.json'):
  if source['file'] not in ('sharedassets2.assets.split0','level2','level1.split0'): continue
  h=hashlib.sha256();parts=[]
  for part in source['parts']:
   member='assets/bin/Data/'+part;payload=z.read(member);h.update(payload)
   parts.append({'member':member,'bytes':len(payload),'sha256':hashlib.sha256(payload).hexdigest()})
  summary['source_verification'].append({'file':source['file'],'apk_member_parts':parts,'apk_combined_sha256':h.hexdigest(),'working_combined_sha256':source['combined_sha256'],'matches_apk':h.hexdigest()==source['combined_sha256']})
(out/'original-config-summary.json').write_text(json.dumps(summary,indent=2,ensure_ascii=False),encoding='utf8')
print('COUNTS',summary['counts']);print('SOURCE MATCHES',[(x['file'],x['matches_apk']) for x in summary['source_verification']]);print('DAY JOB',summary['day_job'])
