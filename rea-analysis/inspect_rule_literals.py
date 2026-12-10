"""Resolve selected static IL2CPP literal slots; no runtime reads."""
import io,struct,json
from pathlib import Path
from elftools.elf.elffile import ELFFile
source=Path.home()/'AppData/Local/Temp/scritchy-original-rules-20261208'
b=(source/'libil2cpp.so').read_bytes();m=(source/'global-metadata.dat').read_bytes();e=ELFFile(io.BytesIO(b))
segments=[s for s in e.iter_segments() if s['p_type']=='PT_LOAD']
def off(v):
    for s in segments:
        if s['p_vaddr']<=v<s['p_vaddr']+s['p_filesz']:return s['p_offset']+v-s['p_vaddr']
    raise ValueError(hex(v))
rel={}
for s in e.iter_sections():
    if s['sh_type']=='SHT_RELA':
        for v,info,add in struct.iter_unpack('<QQq',s.data()):
            if info&0xffffffff==1027:rel[v]=add
def ptr(v):return rel.get(v,struct.unpack_from('<Q',b,off(v))[0])
rows=[]
for slot in [0x4b5ad30,0x4b5d8b0,0x4b5e928,0x4b5ad70]:
    p=ptr(slot);value=ptr(p);usage=(value>>29)&7;index=(value&0x1fffffff)>>1
    r={'slot':hex(slot),'storage_va':hex(p),'encoded':hex(value),'usage':usage,'index':index}
    if usage==5 and index<18372:
        length,data_index=struct.unpack_from('<II',m,256+index*8)
        r['literal']=m[147232+data_index:147232+data_index+length].decode('utf8')
    rows.append(r)
Path('rea-analysis/rules-recovery/native-selected-literals.json').write_text(json.dumps(rows,indent=2))
print(json.dumps(rows,indent=2))
