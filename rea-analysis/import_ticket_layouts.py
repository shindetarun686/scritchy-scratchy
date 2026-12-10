"""Import verified Ticket/SymbolSlot records in serialized hierarchy order."""
import hashlib
import json
from pathlib import Path

root = Path(__file__).resolve().parent.parent
source = root / 'rea-analysis/rules-recovery/all-ticket-prefabs.json'
document = json.loads(source.read_text())
assert not document['errors'], 'Unresolved prefab parse errors'
records = document['records']
layouts = []
def ref(value): return value.get('m_PathID', 0)
for ticket in (r for r in records if r['class'] == 'Ticket'):
    assert ticket['header_verified']
    objects = {o['path_id']: o for o in ticket['scene_objects']}
    transforms = {ref(o['data']['m_GameObject']): o for o in objects.values()
                  if o['class'] in ('Transform', 'RectTransform')}
    slot_records = {ref(r['data']['m_GameObject']): r for r in records
                    if r['file'] == ticket['file'] and r['class'] == 'SymbolSlot'}
    seen = set()
    slots = []
    def walk(path_id):
        assert path_id not in seen, 'Repeated transform in hierarchy'
        seen.add(path_id)
        transform = objects[path_id]['data']
        game_object = ref(transform['m_GameObject'])
        if game_object in slot_records:
            slot = slot_records[game_object]
            assert slot['header_verified']
            position = transform['m_LocalPosition']
            slots.append({'name': objects[game_object]['data']['m_Name'],
                          'x': position['x'], 'y': position['y'],
                          'slotType': slot['data']['slotType'],
                          'customScratchRatio': slot['data']['customScratchRatio'],
                          'sourcePathId': slot['path_id']})
        for child in transform['m_Children']: walk(ref(child))
    parent = ref(ticket['data']['symbolsParent'])
    parent_transform = objects[parent] if objects[parent]['class'] in ('Transform', 'RectTransform') else transforms[parent]
    walk(parent_transform['path_id'])
    assert len(slots) == len(slot_records), 'Unvisited slot component'
    layouts.append({'id': objects[ref(ticket['data']['m_GameObject'])]['data']['m_Name'],
                    'sourceFile': ticket['file'], 'sourceSha256': ticket['source_sha256'],
                    'isCircular': bool(ticket['data']['IsCircular']), 'slots': slots})

layouts.sort(key=lambda row: row['id'])
assert len(layouts) == 27 and sum(len(row['slots']) for row in layouts) == 138
target = root / 'ScritchyScratchyRebuild2/Assets/Resources/OriginalRules/TicketLayouts.json'
target.write_text(json.dumps({'items': layouts}, indent=2), encoding='utf-8')
provenance = {'source': str(source.relative_to(root)),
              'source_sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
              'imported_sha256': hashlib.sha256(target.read_bytes()).hexdigest(),
              'layouts': len(layouts), 'slots': sum(len(row['slots']) for row in layouts),
              'ordering': 'Depth-first serialized m_Children order under Ticket.symbolsParent',
              'limitation': 'Centers are slot-local prefab positions. Coating extents and full original runtime behavior are not established.'}
(target.parent/'ticket-layout-provenance.json').write_text(json.dumps(provenance, indent=2))
print(json.dumps(provenance, indent=2))
for row in layouts:
    print(row['id'], len(row['slots']), [s['slotType'] for s in row['slots']])
