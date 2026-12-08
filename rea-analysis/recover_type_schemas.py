"""Attempt static schemas for the shipped IL2CPP types; never execute game code."""
import json
from pathlib import Path
from UnityPy.helpers.TypeTreeGenerator import TypeTreeGenerator

root=Path(__file__).parent
out=root/'recovered-data'/'type-schemas.json'
result={'unity_version':'6000.0.83f1','types':{},'errors':[]}
try:
    generator=TypeTreeGenerator('6000.0.83f1')
    print('Loading IL2CPP metadata',flush=True)
    generator.load_il2cpp((root/'libil2cpp.so').read_bytes(),(root/'global-metadata.dat').read_bytes())
    for name in ['TicketData','SymbolData','UpgradeData','LoanData','ProgressionGoalData','ProgressionRewardData','CosmeticData','DialogueData']:
        try:
            result['types'][name]=generator.get_nodes_as_json('Assembly-CSharp.dll',name)
            print('SCHEMA',name,flush=True)
        except Exception as exc:result['errors'].append({'type':name,'error':str(exc)})
except Exception as exc:
    result['errors'].append({'phase':'load','error':str(exc)})
out.write_text(json.dumps(result,indent=2),encoding='utf8')
print(json.dumps({'recovered':list(result['types']),'errors':result['errors']}),flush=True)
