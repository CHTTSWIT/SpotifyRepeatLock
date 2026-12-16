@echo off
chcp 936 >nul
setlocal EnableExtensions
title 单曲循环锁定 - 卸载 Spicetify

set "SPIC_DIR=%LOCALAPPDATA%\spicetify"
set "SPIC=%SPIC_DIR%\spicetify.exe"
set "SPIC_CFG=%APPDATA%\spicetify"
set "SPOTIFY=%APPDATA%\Spotify\Spotify.exe"
set "SPICFLAGS="
set "SPICLOG=%TEMP%\spotify-repeat-lock-spicetify-uninstall.log"
set "WT=0"

echo.
echo ==========================================
echo   卸载 Spicetify 并还原 Spotify
echo ==========================================
echo.
echo 说明：本脚本会还原 Spotify 客户端并移除 Spicetify 运行环境，
echo       插件「单曲循环锁定」也会一并被移除。
echo.

echo [1/4] 关闭 Spotify...
taskkill /IM Spotify.exe /F >nul 2>&1
:wait_spotify
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 goto :spotify_closed
set /a "WT+=1"
if %WT% GEQ 15 goto :spotify_closed
ping -n 2 127.0.0.1 >nul
goto :wait_spotify

:spotify_closed
echo       已关闭 Spotify

echo [2/4] 还原 Spotify 客户端...
if exist "%SPIC%" goto :spic_ready
where spicetify >nul 2>&1
if errorlevel 1 goto :no_cli
set "SPIC=spicetify"

:spic_ready
net session >nul 2>&1
if not errorlevel 1 set "SPICFLAGS=--bypass-admin"
"%SPIC%" %SPICFLAGS% restore > "%SPICLOG%" 2>&1
if errorlevel 1 goto :no_cli
echo       已通过 spicetify restore 还原 Spotify 客户端
goto :remove_files

:no_cli
echo       未找到可用的 Spicetify CLI，尝试使用备份直接还原...
if exist "%SPIC_CFG%\Backup\xpui.spa" goto :restore_manual
echo       [警告] 未找到 Spicetify 备份，跳过 Spotify 文件还原。
goto :remove_files

:restore_manual
if exist "%APPDATA%\Spotify\Apps\xpui" rmdir /S /Q "%APPDATA%\Spotify\Apps\xpui" >nul 2>&1
if exist "%APPDATA%\Spotify\Apps\xpui" goto :restore_fail
copy /Y "%SPIC_CFG%\Backup\xpui.spa" "%APPDATA%\Spotify\Apps\xpui.spa" >nul 2>&1
if errorlevel 1 goto :restore_fail
echo       已使用备份还原 Spotify 界面文件
goto :remove_files

:restore_fail
echo       [警告] 无法还原 Spotify 界面文件，请考虑在 Spotify 安装程序中修复或重新安装。

:remove_files
echo [3/4] 删除 Spicetify 程序与配置...
if exist "%SPIC_DIR%" rmdir /S /Q "%SPIC_DIR%" >nul 2>&1
if exist "%SPIC_CFG%" rmdir /S /Q "%SPIC_CFG%" >nul 2>&1
if exist "%SPIC_DIR%" echo       [警告] 未能完全删除 %SPIC_DIR%，请手动删除。
if exist "%SPIC_CFG%" echo       [警告] 未能完全删除 %SPIC_CFG%，请手动删除。
if not exist "%SPIC_DIR%" if not exist "%SPIC_CFG%" echo       已删除 Spicetify 程序与配置

echo [4/4] 启动 Spotify...
ping -n 2 127.0.0.1 >nul
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 if exist "%SPOTIFY%" start "" "%SPOTIFY%"

echo.
echo ==========================================
echo   卸载完成
echo ==========================================
echo   Spotify 客户端已还原，Spicetify 与插件已移除。
echo.
pause
exit /b 0