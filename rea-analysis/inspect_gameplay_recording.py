"""Extract timestamped evidence frames from the user-supplied gameplay video."""
import argparse
import hashlib
import json
import math
from pathlib import Path

import cv2
from PIL import Image, ImageDraw

parser = argparse.ArgumentParser()
parser.add_argument('source', type=Path)
parser.add_argument('--out', type=Path, required=True)
parser.add_argument('--step', type=float, default=8)
parser.add_argument('--times', type=float, nargs='*')
args = parser.parse_args()
assert args.step > 0
args.out.mkdir(parents=True, exist_ok=True)
capture = cv2.VideoCapture(str(args.source))
assert capture.isOpened(), 'Video could not be opened'
orientation = int(capture.get(cv2.CAP_PROP_ORIENTATION_META)) % 360
capture.set(cv2.CAP_PROP_ORIENTATION_AUTO, 0)
fps = capture.get(cv2.CAP_PROP_FPS)
count = capture.get(cv2.CAP_PROP_FRAME_COUNT)
duration = count / fps
metadata = {'source': str(args.source.resolve()),
            'source_sha256': hashlib.sha256(args.source.read_bytes()).hexdigest(),
            'source_bytes': args.source.stat().st_size,
            'width': int(capture.get(cv2.CAP_PROP_FRAME_WIDTH)),
            'height': int(capture.get(cv2.CAP_PROP_FRAME_HEIGHT)),
            'display_rotation_clockwise': orientation,
            'fps': fps, 'frame_count': count, 'duration_seconds': duration,
            'decoder': 'OpenCV ' + cv2.__version__,
            'limitations': ['Frame sampling is not continuous review.',
                            'Visual recordings do not establish internal RNG, code branches or hidden state.',
                            'Audio is not analyzed by this frame extractor.']}
print(json.dumps(metadata), flush=True)
times = args.times if args.times is not None else [index * args.step for index in range(math.ceil(duration / args.step))]
frames = []
for requested in times:
    if requested >= duration:
        continue
    capture.set(cv2.CAP_PROP_POS_MSEC, requested * 1000)
    ok, frame = capture.read()
    if not ok:
        raise RuntimeError('Frame decode failed at ' + str(requested))
    rotation = {90: cv2.ROTATE_90_CLOCKWISE, 180: cv2.ROTATE_180,
                270: cv2.ROTATE_90_COUNTERCLOCKWISE}.get(orientation)
    if rotation is not None:
        frame = cv2.rotate(frame, rotation)
    actual = capture.get(cv2.CAP_PROP_POS_MSEC) / 1000
    name = 'frame-' + f'{requested:08.3f}'.replace('.', '-') + '.jpg'
    cv2.imwrite(str(args.out / name), frame, [cv2.IMWRITE_JPEG_QUALITY, 90])
    frames.append({'requested_seconds': requested, 'decoded_seconds': actual,
                   'frame_file': name,
                   'sha256': hashlib.sha256((args.out / name).read_bytes()).hexdigest()})
    print('FRAME', requested, name, flush=True)
capture.release()
for page in range(math.ceil(len(frames) / 20)):
    subset = frames[page * 20:(page + 1) * 20]
    sheet = Image.new('RGB', (1440, 225 * math.ceil(len(subset) / 4)), '#202026')
    draw = ImageDraw.Draw(sheet)
    for index, item in enumerate(subset):
        thumb = Image.open(args.out / item['frame_file'])
        thumb.thumbnail((360, 200))
        x, y = index % 4 * 360, index // 4 * 225
        sheet.paste(thumb, (x + (360 - thumb.width) // 2, y))
        sec = item['requested_seconds']
        draw.text((x + 8, y + 203), f'{int(sec // 60):02}:{sec % 60:06.3f}', fill='white')
    sheet.save(args.out / f'contact-sheet-{page + 1:02}.jpg', quality=92)
metadata['sampling_seconds'] = args.step if args.times is None else None
metadata['frames'] = frames
(args.out / 'manifest.json').write_text(json.dumps(metadata, indent=2), encoding='utf-8')
print('EXTRACTION_COMPLETE frames=' + str(len(frames)), flush=True)
