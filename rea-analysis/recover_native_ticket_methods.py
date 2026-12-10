"""Static local ELF probe. Candidate registration matches remain analyst inferences."""
import io,json,struct,hashlib
from capstone import Cs,CS_ARCH_ARM64,CS_MODE_LITTLE_ENDIAN
from pathlib import Path
from elftools.elf.elffile import ELFFile
from elftools.elf.relocation import RelocationSection

source=Path.home()/'AppData/Local/Temp/scritchy-original-rules-20261208'
out=Path(__file__).parent/'rules-recovery';out.mkdir(exist_ok=True)
raw=(source/'libil2cpp.so').read_bytes(); elf=ELFFile(io.BytesIO(raw))
loads=[s for s in elf.iter_segments() if s['p_type']=='PT_LOAD']
def offset(va):
    for s in loads:
        if s['p_vaddr']<=va<s['p_vaddr']+s['p_filesz']:return s['p_offset']+va-s['p_vaddr']
    raise ValueError(hex(va))
def address(off):
    for s in loads:
        if s['p_offset']<=off<s['p_offset']+s['p_filesz']:return s['p_vaddr']+off-s['p_offset']
    raise ValueError(hex(off))
relocations={}
for sec in elf.iter_sections():
    if isinstance(sec,RelocationSection):
        for r in sec.iter_relocations():
            if r['r_info_type']==1027:relocations[r['r_offset']]=r['r_addend']
def ptr(va):return relocations.get(va,struct.unpack_from('<Q',raw,offset(va))[0])
name_off=raw.index(b'Assembly-CSharp.dll\0');name_va=address(name_off)
refs=[a for a,v in relocations.items() if v==name_va]
needle=struct.pack('<Q',name_va);pos=0
while (pos:=raw.find(needle,pos))>=0:
    if pos%8==0:
        va=address(pos)
        if va not in refs:refs.append(va)
    pos+=1
candidates=[]
for va in refs:
    try:
        words=[ptr(va+i*8) for i in range(5)]
        count=words[1]; table=words[2]
        item={'module_va':hex(va),'name_va':hex(words[0]),'method_count':count,'table_va':hex(table)}
        if 100<count<20000:
            values=[ptr(table+i*8) for i in range(min(count,12))]
            item['first_method_vas']=[hex(v) for v in values]
        candidates.append(item)
    except Exception as e:candidates.append({'module_va':hex(va),'error':str(e)})
metadata=(source/'global-metadata.dat').read_bytes()
methods=[]
strings_offset=734568;methods_offset=2967160
for index in range(57506,57618):
    values=struct.unpack_from('<7I4H',metadata,methods_offset+index*36)
    name_start=strings_offset+values[0];name=metadata[name_start:metadata.index(b'\0',name_start)].decode()
    methods.append({'index':index,'name':name,'words':values})
result={'binary_sha256':hashlib.sha256(raw).hexdigest(),'metadata_sha256':hashlib.sha256(metadata).hexdigest(),'candidates':candidates,'metadata_methods':methods,'limitation':'Candidate module and method linkage require validation; this probe does not execute original code.'}
(out/'native-ticket-probe.json').write_text(json.dumps(result,indent=2),newline='\n')
print(json.dumps({'candidates':candidates,'sample_methods':[m for m in methods if m['name'] in ('GenerateSymbols','GetValue','GetMult','GetLuckIndex')]},indent=2),flush=True)
valid=[c for c in candidates if 100<c.get('method_count',0)<20000 and c.get('first_method_vas')]
assert len(valid)==1,'Module ownership remains ambiguous'
module=valid[0];table=int(module['table_va'],16);count=module['method_count']
pointers=[ptr(table+i*8) for i in range(count)]
unique=sorted(set(p for p in pointers if p)); names={};all_methods=[]
def text_at(index):
    start=strings_offset+index;return metadata[start:metadata.index(b'\0',start)].decode()
for index in range(93701):
    values=struct.unpack_from('<7I4H',metadata,methods_offset+index*36)
    owner=values[1]
    if not 7602<=owner<8107:continue
    token=values[6];slot=(token&0xffffff)-1
    assert token>>24==6 and 0<=slot<count,(index,hex(token))
    type_name=text_at(struct.unpack_from('<I',metadata,9558832+owner*88)[0])
    name=type_name+'::'+text_at(values[0]);va=pointers[slot]
    row={'metadata_index':index,'token':hex(token),'slot':slot,'name':name,'address':hex(va)}
    all_methods.append(row);names.setdefault(va,[]).append(name)
(out/'native-game-method-candidates.json').write_text(json.dumps({'module':module,'methods':all_methods,'limitation':'Analyst-derived linkage using metadata tokens and ELF RELATIVE relocations; not REA-verified native links or runtime traces.'},indent=2),newline='\n')
decoder=Cs(CS_ARCH_ARM64,CS_MODE_LITTLE_ENDIAN)
requested={'Ticket::GenerateSymbols','Ticket::GenerateShuffled','Ticket::GenerateCustom','Ticket::GetValue','Ticket::GetMult','Ticket::GetLuckIndex','SymbolData::GetValue','UpgradeData::GetPrice','UpgradeData::GetValue','ProgressionManager::Update','PlayerWallet::ModifyMoney','TicketProgressionManager::GetLevel','TicketProgressionManager::GetValueMult'}
for row in all_methods:
    if row['name'] not in requested:continue
    va=int(row['address'],16)
    if not va:continue
    next_va=next((p for p in unique if p>va),va+4096);length=min(next_va-va,20000)
    lines=[json.dumps(row),'EXTENT '+hex(length)+' (next module pointer; may include padding or omit cold blocks)']
    for ins in decoder.disasm(raw[offset(va):offset(va)+length],va):
        annotation=''
        if ins.mnemonic in ('bl','b') and ins.op_str.startswith('#'):
            target=int(ins.op_str[1:],16); annotation=' ; '+','.join(names.get(target,[]))
        lines.append(f'{ins.address:08x}  {ins.mnemonic:8} {ins.op_str}{annotation}')
    dest=out/(row['name'].replace('::','__')+'.asm.txt');dest.write_text('\n'.join(line.rstrip() for line in lines),newline='\n')
    print('ASM',row['name'],hex(va),length,flush=True)
