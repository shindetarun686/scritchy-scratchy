"""Convert recovered TextAsset JSON to Unity JsonUtility arrays without balance edits."""
import hashlib,json
from pathlib import Path

root=Path(__file__).resolve().parent.parent
source=root/'rea-analysis/rules-recovery'
dest=root/'ScritchyScratchyRebuild2/Assets/Resources/OriginalRules'
dest.mkdir(parents=True,exist_ok=True)
files={name:next((source/'text-assets').glob('*__'+name+'.json')) for name in
       ('TicketData','SymbolData','UpgradeData','ProgressionGoalData','NoLuckSymbolChanceData',
        'PerkData','LoanData','MachineTiersData','ChallengeData')}
manifest={'apk_sha256':json.loads((source/'source-snapshot.json').read_text())['apk_sha256'],
          'scope':'Serialized data from supplied APK; importing data does not establish native formula parity.',
          'files':[]}
for name,path in files.items():
    payload=path.read_bytes();data=json.loads(payload)
    values=list(data.values()) if isinstance(data,dict) else data
    target=dest/(name+'.json');target.write_text(json.dumps({'items':values},ensure_ascii=False,indent=2),encoding='utf8')
    manifest['files'].append({'name':name,'source':str(path.relative_to(root)),
                             'source_sha256':hashlib.sha256(payload).hexdigest(),
                             'imported_sha256':hashlib.sha256(target.read_bytes()).hexdigest(),
                             'count':len(values)})
(dest/'provenance.json').write_text(json.dumps(manifest,indent=2))
print(json.dumps(manifest,indent=2))
