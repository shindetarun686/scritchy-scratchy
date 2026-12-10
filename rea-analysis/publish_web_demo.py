"""Wire the actual Unity WebGL output into the localhost entry page."""
import hashlib,json,shutil
from pathlib import Path
root=Path(__file__).resolve().parent.parent
preview=root/'preview';build=preview/'unity/Build'
def artifact(suffix):
    files=list(build.glob('*'+suffix))
    assert len(files)==1,(suffix,[p.name for p in files])
    assert files[0].stat().st_size>0,files[0]
    digest=hashlib.sha256(files[0].read_bytes()).hexdigest()[:12]
    return files[0].relative_to(preview).as_posix()+'?v='+digest
config={'arguments':[],'loaderUrl':artifact('.loader.js'),'dataUrl':artifact('.data'),
        'frameworkUrl':artifact('.framework.js'),'codeUrl':artifact('.wasm'),
        'streamingAssetsUrl':'unity/StreamingAssets','companyName':'Local Reconstruction',
        'productName':'Scritchy Recreation','productVersion':'1.0'}
(preview/'web-build.json').write_text(json.dumps(config,indent=2),newline='\n')
if not (preview/'downloads.html').exists():shutil.copy2(preview/'index.html',preview/'downloads.html')
shutil.copy2(preview/'web-demo.html',preview/'index.html')
print('WEB_DEMO_PUBLISHED',json.dumps(config),flush=True)
