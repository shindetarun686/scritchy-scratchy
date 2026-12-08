import json, hashlib, os, ctypes
from pathlib import Path
from TypeTreeGeneratorAPI import TypeTreeGenerator
import TypeTreeGeneratorAPI.TypeTreeGenerator as api_module

out=Path(__file__).parent
root=out.parent
stable=Path(os.environ['TEMP'])/'scritchy-original-rules-20261208'
def source(name):
    p=stable/name
    return p if p.exists() else root/name
r={'unity_version':'6000.0.83f1','sources':{},'schemas':{},'errors':[]}
for n in ('libil2cpp.so','global-metadata.dat'):
    p=source(n); r['sources'][n]={'path':str(p),'sha256':hashlib.sha256(p.read_bytes()).hexdigest()}
g=TypeTreeGenerator('6000.0.83f1')
print('Loading',flush=True)
g.load_il2cpp(source('libil2cpp.so').read_bytes(),source('global-metadata.dat').read_bytes())
r['assemblies']=g.get_loaded_dll_names()
print('Assemblies',r['assemblies'],flush=True)
# API 0.0.10 calls a misspelled free symbol. Inspect definitions directly and free using the bound valid symbol.
import importlib
am=importlib.import_module('TypeTreeGeneratorAPI.TypeTreeGenerator')
np=ctypes.POINTER(ctypes.c_char_p)(); nc=ctypes.c_int()
status=am.DLL.TypeTreeGenerator_getMonoBehaviourDefinitions(g.ptr,ctypes.byref(np),ctypes.byref(nc))
if status==0:
    arr=ctypes.cast(np,ctypes.POINTER(ctypes.c_char_p*(nc.value*2))).contents
    names=[x.decode('utf8') for x in arr]
    r['definitions']=list(zip(names[::2],names[1::2]))
    am.DLL.TypeTreeGenerator_freeMonoBehaviourDefinitions(np,nc)
else:r['errors'].append({'phase':'definitions','status':status})
(out/'schema-probe.json').write_text(json.dumps(r,indent=2),encoding='utf8')
targets=['TicketData','SymbolData','UpgradeData','LoanData','ProgressionGoalData','ProgressionRewardData','CosmeticData','DialogueData']
targetdefs=[(asm,n) for asm,n in r.get('definitions',[]) if asm.startswith('Assembly-CSharp')]
print('Game defs',targetdefs,flush=True)
for asm,name in targetdefs:
    try:
        r['schemas'][name]={'assembly':asm,'nodes':json.loads(g.get_nodes_as_json(asm,name))}
        print('SCHEMA',asm,name,flush=True)
    except Exception as e:r['errors'].append({'type':name,'assembly':asm,'error':str(e)})
for name in targets:
    if name in r['schemas']: continue
    for asm in [a for a in r['assemblies'] if 'Assembly-CSharp' in a]+['Assembly-CSharp','Assembly-CSharp.dll']:
        try:
            r['schemas'][name]={'assembly':asm,'nodes':json.loads(g.get_nodes_as_json(asm,name))}
            print('SCHEMA',asm,name,flush=True);break
        except Exception as e:r['errors'].append({'type':name,'assembly':asm,'error':str(e)})
(out/'schema-probe.json').write_text(json.dumps(r,indent=2),encoding='utf8')
print('DONE',list(r['schemas']),flush=True)
