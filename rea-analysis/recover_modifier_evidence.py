"""Recover modifier constants from hashed shipped IL2CPP data; no execution."""
import hashlib, io, json, struct
from pathlib import Path
from capstone import Cs, CS_ARCH_ARM64, CS_MODE_LITTLE_ENDIAN
from elftools.elf.elffile import ELFFile

root = Path(__file__).resolve().parent
raw = (root/'libil2cpp.so').read_bytes()
metadata = (root/'global-metadata.dat').read_bytes()
assert hashlib.sha256(raw).hexdigest() == '15c4b1f873eb5263d27a0653a32aadf6a6fc400918f5ab8971021279fa96e1fd'
assert hashlib.sha256(metadata).hexdigest() == 'ec165f57f405fd3242e80ad161bce2813d1403dc77bfbac99233487bc3ccbadd'
elf = ELFFile(io.BytesIO(raw))
segments = [s for s in elf.iter_segments() if s['p_type'] == 'PT_LOAD']
def off(va):
    for s in segments:
        if s['p_vaddr'] <= va < s['p_vaddr'] + s['p_filesz']:
            return s['p_offset'] + va - s['p_vaddr']
    raise ValueError(hex(va))
relocations = {}
for section in elf.iter_sections():
    if section['sh_type'] == 'SHT_RELA':
        for va, info, addend in struct.iter_unpack('<QQq', section.data()):
            if info & 0xffffffff == 1027: relocations[va] = addend
def ptr(va): return relocations.get(va, struct.unpack_from('<Q', raw, off(va))[0])
def string(index):
    start = 734568 + index
    return metadata[start:metadata.index(b'\0', start)].decode()
defaults = {field:(typ,index) for field,typ,index in struct.iter_unpack('<iii', metadata[6373084:6542932])}
enums = {}
for name, first, last in [('PerkType',34813,34854), ('ChallengeRule',33756,33794)]:
    rows = {}
    for field in range(first,last+1):
        name_index = struct.unpack_from('<I',metadata,7995300+field*12)[0]
        typ, data_index = defaults[field]
        assert data_index >= 0
        # Version 31 integer defaults are compressed signed integers. These
        # particular enums fit the single-byte zig-zag representation.
        encoded=metadata[6542936+data_index]
        assert encoded<128, 'Enum default exceeds single-byte representation'
        rows[string(name_index)] = ~(encoded>>1) if encoded&1 else encoded>>1
    enums[name] = rows
literals = []
for slot in [0x4b602a0,0x4b5a768,0x4b5bde0,0x4b5bb38,0x4b5bf40,0x4b5ad68]:
    storage=ptr(slot); encoded=ptr(storage)
    usage=(encoded>>29)&7; index=(encoded&0x1fffffff)>>1
    row={'slot':hex(slot),'usage':usage,'index':index}
    if usage==5 and index<18372:
        length,start=struct.unpack_from('<II',metadata,256+index*8)
        row['literal']=metadata[147232+start:147232+start+length].decode()
    literals.append(row)
decoder=Cs(CS_ARCH_ARM64,CS_MODE_LITTLE_ENDIAN)
max_instructions=[f'{i.address:08x} {i.mnemonic} {i.op_str}' for i in decoder.disasm(raw[off(0x3a95be0):off(0x3a95be0)+64],0x3a95be0)]
result={'binary_sha256':hashlib.sha256(raw).hexdigest(),'metadata_sha256':hashlib.sha256(metadata).hexdigest(),'enums':enums,'literals':literals,'type4_helper_at_0x3a95be0':max_instructions,'untouched_slot_epsilon':struct.unpack_from('<f',raw,off(0xcc4278))[0], 'limitation':'Static candidate linkage and inferred native control flow; no original runtime trace.'}
(root/'rules-recovery/modifier-native-evidence.json').write_text(json.dumps(result,indent=2))
print(json.dumps(result,indent=2))
