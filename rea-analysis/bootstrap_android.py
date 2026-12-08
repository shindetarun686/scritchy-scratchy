"""Install the selected editor's portable Android build dependencies.

URLs and versions come from Unity's release manifest saved in unity-release.json.
This development build uses Mono, so the IL2CPP-only NDK is omitted initially.
"""
import argparse,concurrent.futures,hashlib,json,shutil,urllib.request,zipfile
from pathlib import Path

root=Path(__file__).parent
manifest=json.loads((root/'unity-release.json').read_text())
download=next(d for d in manifest['results'][0]['downloads'] if d['platform']=='WINDOWS' and d['architecture']=='X86_64')
android=next(m for m in download['modules'] if m['id']=='android')
all_modules=[]
def walk(module):
    all_modules.append(module)
    for child in module.get('subModules',[]):walk(child)
walk(android)
parser=argparse.ArgumentParser();parser.add_argument('--module',action='append');args=parser.parse_args()
selected=[m for m in all_modules if (m['id'] in args.module if args.module else (m['id'].startswith('android-open-jdk-') or m['id'] in ('cmake-3.22.1','android-sdk-build-tools-36.0.0','android-sdk-platform-tools-37.0.1','android-sdk-platforms-36','android-sdk-command-line-tools-16.0')))]
base=root/'toolchain/android';cache=root/'toolchain/android-downloads'
cache.mkdir(parents=True,exist_ok=True);base.mkdir(parents=True,exist_ok=True)
def install(m):
    name=m['id'];archive=cache/(name+'.zip');expected=int(m['downloadSize']['value'])
    if not archive.exists() or archive.stat().st_size!=expected:
        print('DOWNLOAD',name,expected,flush=True)
        with urllib.request.urlopen(m['url'],timeout=60) as response,archive.open('wb') as output:
            shutil.copyfileobj(response,output,1024*1024)
    if archive.stat().st_size!=expected:raise ValueError('Incomplete download: '+name)
    integrity=m.get('integrity','')
    if integrity.startswith('sha384-'):
        import base64
        digest=base64.b64encode(hashlib.sha384(archive.read_bytes()).digest()).decode()
        if digest!=integrity.split('-',1)[1]:raise ValueError('Checksum mismatch: '+name)
    print('EXTRACT',name,flush=True)
    suffix=m['destination'].split('/AndroidPlayer/',1)[1]
    dest=(base/suffix).resolve()
    if not dest.is_relative_to(base.resolve()):raise ValueError('Destination escaped toolchain')
    with zipfile.ZipFile(archive) as z:
        for member in z.infolist():
            target=(dest/member.filename).resolve()
            if not target.is_relative_to(base.resolve()):raise ValueError('Unsafe archive path')
        z.extractall(dest)
    rename=m.get('extractedPathRename')
    if rename:
        source=base/rename['from'].split('/AndroidPlayer/',1)[1]
        target=base/rename['to'].split('/AndroidPlayer/',1)[1]
        if not source.resolve().is_relative_to(base.resolve()) or not target.resolve().is_relative_to(base.resolve()):raise ValueError('Rename escaped toolchain')
        if source.exists() and source!=target:
            target.mkdir(parents=True,exist_ok=True)
            for child in source.iterdir():
                if child.is_dir():shutil.copytree(child,target/child.name,dirs_exist_ok=True)
                else:shutil.copy2(child,target/child.name)
    print('INSTALLED',name,flush=True)
    return name
with concurrent.futures.ThreadPoolExecutor(max_workers=3) as pool:
    installed=list(pool.map(install,selected))
previous=json.loads((base/'installed.json').read_text()) if (base/'installed.json').exists() else []
(base/'installed.json').write_text(json.dumps(sorted(set(previous+installed)),indent=2))
print('ANDROID_DEPENDENCIES_READY',str(base.resolve()),flush=True)
