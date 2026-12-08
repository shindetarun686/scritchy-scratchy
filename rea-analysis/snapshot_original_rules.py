"""Acquire stable same-APK IL2CPP inputs outside the OneDrive working tree."""
import hashlib,json,os,shutil,time,zipfile
from pathlib import Path

root=Path(__file__).resolve().parent.parent
apk=root/'Scritchy-Scratchy-v1.2.98-unlocked-apkvision.apk'
snapshot=Path(os.environ['TEMP'])/'scritchy-original-rules-20261208'
snapshot.mkdir(parents=True,exist_ok=True)
out=root/'rea-analysis/rules-recovery';out.mkdir(exist_ok=True)
manifest={'apk':str(apk),'apk_sha256':hashlib.file_digest(apk.open('rb'),'sha256').hexdigest(),
          'reference':'User-supplied unlocked APK; official-release equivalence is not established','inputs':[]}
with zipfile.ZipFile(apk) as archive:
    for member in ['assets/bin/Data/Managed/Metadata/global-metadata.dat','lib/arm64-v8a/libil2cpp.so']:
        destination=snapshot/Path(member).name
        with archive.open(member) as source,destination.open('wb') as target:shutil.copyfileobj(source,target)
        first=destination.stat();digest=hashlib.file_digest(destination.open('rb'),'sha256').hexdigest()
        time.sleep(.2);second=destination.stat()
        assert (first.st_size,first.st_mtime_ns)==(second.st_size,second.st_mtime_ns),destination
        manifest['inputs'].append({'member':member,'snapshot':str(destination),'bytes':first.st_size,'sha256':digest})
(out/'source-snapshot.json').write_text(json.dumps(manifest,indent=2))
print(json.dumps(manifest),flush=True)
