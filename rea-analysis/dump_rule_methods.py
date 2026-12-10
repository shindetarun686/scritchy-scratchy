"""Dump selected shipped AArch64 bytes using the separately recorded candidate map."""
import io,json,sys,re
from pathlib import Path
from elftools.elf.elffile import ELFFile
from capstone import Cs,CS_ARCH_ARM64,CS_MODE_LITTLE_ENDIAN
root=Path(__file__).parent/'rules-recovery'
methods=json.loads((root/'native-game-method-candidates.json').read_text())['methods']
binary=Path(__file__).parent/'libil2cpp.so'
if not binary.exists():binary=Path.home()/'AppData/Local/Temp/scritchy-original-rules-20261208/libil2cpp.so'
raw=binary.read_bytes()
import hashlib
assert hashlib.sha256(raw).hexdigest()=='15c4b1f873eb5263d27a0653a32aadf6a6fc400918f5ab8971021279fa96e1fd','Unexpected native artifact identity'
segments=[s for s in ELFFile(io.BytesIO(raw)).iter_segments() if s['p_type']=='PT_LOAD']
def offset(va):
    for s in segments:
        if s['p_vaddr']<=va<s['p_vaddr']+s['p_filesz']:return s['p_offset']+va-s['p_vaddr']
    raise ValueError(hex(va))
names={}
for m in methods:names.setdefault(int(m['address'],16),[]).append(m['name'])
addresses=sorted(a for a in names if a)
selected=sys.argv[1:] or ['SymbolSlot::GetValue','PlayerWallet::AddMoney','PlayerWallet::ForceSubtract','ProgressionManager::OnMoneyEarned','TicketProgressionManager::AddXPToTicket','TicketProgressionManager::GetXPNeeded','Helper::GetPredictedValueFloat']
for m in methods:
    if m['name'] not in selected:continue
    va=int(m['address'],16)
    if not va:continue
    length=min(next(a for a in addresses if a>va)-va,40000)
    lines=[json.dumps(m),'EXTENT '+hex(length)+' (next candidate pointer; not a proven complete function extent)']
    for ins in Cs(CS_ARCH_ARM64,CS_MODE_LITTLE_ENDIAN).disasm(raw[offset(va):offset(va)+length],va):
        annotation=''
        if ins.mnemonic in ('bl','b') and ins.op_str.startswith('#'):
            annotation=' ; '+','.join(names.get(int(ins.op_str[1:],16),[]))
        lines.append(f'{ins.address:08x}  {ins.mnemonic:8} {ins.op_str}{annotation}')
    dest=root/(re.sub(r'[^A-Za-z0-9_.-]','_',m['name'].replace('::','__'))+'.asm.txt');dest.write_text('\n'.join(line.rstrip() for line in lines),newline='\n')
    print('ASM',m['name'],hex(va),length,flush=True)
