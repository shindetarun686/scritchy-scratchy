@echo off
if not exist "%~dp0preview\web-build.json" (
  echo The Unity web build is not ready. See rea-analysis\CURRENT_STATUS.txt.
  pause
  exit /b 1
)
echo Open http://127.0.0.1:8765/ in your browser.
echo Keep this window open while playing. Press Ctrl+C to stop the server.
python -m http.server 8765 --bind 127.0.0.1 --directory "%~dp0preview"
pause
