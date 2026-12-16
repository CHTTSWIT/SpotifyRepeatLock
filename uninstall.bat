@echo off
chcp 936 >nul
setlocal EnableExtensions
title 单曲循环锁定 - 卸载插件

set "SPIC=%LOCALAPPDATA%\spicetify\spicetify.exe"
set "SPIC_CFG=%APPDATA%\spicetify"
set "SPOTIFY=%APPDATA%\Spotify\Spotify.exe"
set "SPICFLAGS="
set "SPICLOG=%TEMP%\spotify-repeat-lock-uninstall.log"
set "WT=0"
set "HAS_SPIC=1"

echo.
echo ==========================================
echo   卸载 单曲循环锁定 插件
echo ==========================================
echo.
echo 说明：本脚本只移除插件，不会卸载 Spicetify。
echo       如需彻底还原 Spotify 并卸载 Spicetify，请运行 uninstall-spicetify.bat。
echo.

echo [1/4] 检查 Spicetify...
if exist "%SPIC%" goto :spic_ok
where spicetify >nul 2>&1
if not errorlevel 1 (
  set "SPIC=spicetify"
  goto :spic_ok
)
set "HAS_SPIC=0"
echo       未找到 Spicetify CLI，将直接清理扩展文件
goto :spic_done

:spic_ok
net session >nul 2>&1
if not errorlevel 1 set "SPICFLAGS=--bypass-admin"
echo       Spicetify 已就绪

:spic_done
echo [2/4] 移除扩展...
taskkill /IM Spotify.exe /F >nul 2>&1
:wait_spotify
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 goto :spotify_closed
set /a "WT+=1"
if %WT% GEQ 15 goto :spotify_closed
ping -n 2 127.0.0.1 >nul
goto :wait_spotify

:spotify_closed
if exist "%SPIC_CFG%\Extensions\repeat-lock.js" del /F /Q "%SPIC_CFG%\Extensions\repeat-lock.js" >nul 2>&1
if "%HAS_SPIC%"=="0" goto :manual_clean
"%SPIC%" %SPICFLAGS% config extensions repeat-lock.js- >> "%SPICLOG%" 2>&1
echo       已从 Spicetify 配置中移除 repeat-lock.js
goto :apply_step

:manual_clean
if exist "%APPDATA%\Spotify\Apps\xpui\extensions\repeat-lock.js" del /F /Q "%APPDATA%\Spotify\Apps\xpui\extensions\repeat-lock.js" >nul 2>&1
if exist "%SPIC_CFG%\config-xpui.ini" powershell -NoProfile -ExecutionPolicy Bypass -Command "$p=Join-Path $env:APPDATA 'spicetify\config-xpui.ini'; if (Test-Path $p) { $c=[IO.File]::ReadAllText($p); $c=[regex]::Replace($c,'repeat-lock\.js,?',''); [IO.File]::WriteAllText($p,$c) }"
if exist "%APPDATA%\Spotify\Apps\xpui\index.html" powershell -NoProfile -ExecutionPolicy Bypass -Command "$p=Join-Path $env:APPDATA 'Spotify\Apps\xpui\index.html'; if (Test-Path $p) { $c=[IO.File]::ReadAllText($p); $c=[regex]::Replace($c,'(?m)^.*extensions/repeat-lock\.js.*\r?\n?',''); $q=[char]34; $c=$c.Replace($q+'repeat-lock.js'+$q+',',''); [IO.File]::WriteAllText($p,$c) }"
echo       已清理扩展文件
goto :restart

:apply_step
echo [3/4] 重新应用 Spicetify...
"%SPIC%" %SPICFLAGS% apply >> "%SPICLOG%" 2>&1
if errorlevel 1 goto :apply_warn
if not exist "%APPDATA%\Spotify\Apps\xpui\index.html" goto :apply_warn
if exist "%APPDATA%\Spotify\Apps\xpui\extensions\repeat-lock.js" del /F /Q "%APPDATA%\Spotify\Apps\xpui\extensions\repeat-lock.js" >nul 2>&1
findstr /C:"repeat-lock.js" "%APPDATA%\Spotify\Apps\xpui\index.html" >nul 2>&1
if not errorlevel 1 goto :apply_warn
echo       已重新生成 Spotify 界面文件
goto :restart

:apply_warn
echo       [警告] Spicetify 重新应用失败，详细日志：%SPICLOG%
echo       扩展配置已移除；如界面异常可重新运行 install-spicetify.bat 后再卸载。

:restart
echo [4/4] 重新启动 Spotify...
ping -n 2 127.0.0.1 >nul
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 if exist "%SPOTIFY%" start "" "%SPOTIFY%"

echo.
echo ==========================================
echo   卸载完成
echo ==========================================
echo   插件已移除，Spicetify 运行环境保持不变。
echo.
pause
exit /b 0