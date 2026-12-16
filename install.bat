@echo off
chcp 936 >nul
setlocal EnableExtensions
title 单曲循环锁定 - 安装插件

set "ROOT=%~dp0"
set "EXT_SRC=%ROOT%extension\repeat-lock.js"
set "SPIC=%LOCALAPPDATA%\spicetify\spicetify.exe"
set "SPIC_CFG=%APPDATA%\spicetify"
set "SPOTIFY=%APPDATA%\Spotify\Spotify.exe"
set "SPICFLAGS="
set "SPICLOG=%TEMP%\spotify-repeat-lock-install.log"
set "WT=0"

echo.
echo ==========================================
echo   安装 单曲循环锁定 插件
echo ==========================================
echo.

if not exist "%EXT_SRC%" goto :missing_ext

echo [1/5] 检查 Spicetify 环境...
if exist "%SPIC%" goto :spic_ok
where spicetify >nul 2>&1
if not errorlevel 1 (
  set "SPIC=spicetify"
  goto :spic_ok
)
echo       [错误] 未检测到 Spicetify。
echo       请先运行 install-spicetify.bat 安装 Spicetify，然后再运行本脚本。
echo.
pause
exit /b 1

:spic_ok
net session >nul 2>&1
if not errorlevel 1 set "SPICFLAGS=--bypass-admin"
if not exist "%SPOTIFY%" goto :no_spotify
if not exist "%SPIC_CFG%\Backup\xpui.spa" goto :no_backup
echo       Spicetify 已就绪

echo [2/5] 复制扩展文件...
if not exist "%SPIC_CFG%\Extensions" mkdir "%SPIC_CFG%\Extensions" >nul 2>&1
copy /Y "%EXT_SRC%" "%SPIC_CFG%\Extensions\repeat-lock.js" >nul 2>&1
if errorlevel 1 goto :copy_fail
echo       已复制到 %SPIC_CFG%\Extensions\repeat-lock.js

echo [3/5] 注册扩展...
"%SPIC%" %SPICFLAGS% config extensions repeat-lock.js > "%SPICLOG%" 2>&1
if errorlevel 1 goto :config_fail
echo       已写入 Spicetify 扩展配置

echo [4/5] 应用到 Spotify...
taskkill /IM Spotify.exe /F >nul 2>&1
:wait_spotify
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 goto :spotify_closed
set /a "WT+=1"
if %WT% GEQ 15 goto :spotify_closed
ping -n 2 127.0.0.1 >nul
goto :wait_spotify

:spotify_closed
"%SPIC%" %SPICFLAGS% apply >> "%SPICLOG%" 2>&1
if errorlevel 1 goto :apply_fail
if not exist "%APPDATA%\Spotify\Apps\xpui\extensions\repeat-lock.js" goto :apply_fail
echo       已注入 Spotify

echo [5/5] 启动 Spotify...
ping -n 2 127.0.0.1 >nul
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 if exist "%SPOTIFY%" start "" "%SPOTIFY%"

echo.
echo ==========================================
echo   安装完成
echo ==========================================
echo   在 Spotify 任意歌单或歌曲上点击右键：
echo   循环模式锁定 -^> 锁定单曲循环 / 锁定列表循环
echo   两项可同时勾选；默认已开启「锁定单曲循环」。
echo   以后如需卸载插件，请运行 uninstall.bat。
echo.
pause
exit /b 0

:missing_ext
echo [错误] 缺少 extension\repeat-lock.js，请完整解压项目后重新运行。
echo.
pause
exit /b 1

:no_spotify
echo [错误] 未检测到 Windows 桌面版 Spotify。
echo       请先安装 Spotify，然后重新运行本脚本。
echo.
pause
exit /b 1

:no_backup
echo [错误] 尚未初始化 Spicetify 备份。
echo       请先运行 install-spicetify.bat，完成后再运行本脚本。
echo.
pause
exit /b 1

:copy_fail
echo [错误] 复制扩展文件失败，请确认磁盘可写后重试。
echo.
pause
exit /b 1

:config_fail
echo [错误] 写入 Spicetify 扩展配置失败，详细日志：%SPICLOG%
echo.
pause
exit /b 1

:apply_fail
echo [错误] 应用 Spicetify 扩展失败，详细日志：%SPICLOG%
echo       请确认 Spotify 已关闭，然后重新运行本脚本。
echo.
pause
exit /b 1