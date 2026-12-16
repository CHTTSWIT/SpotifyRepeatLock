@echo off
chcp 936 >nul
setlocal EnableExtensions
title 单曲循环锁定 - 安装 Spicetify

set "SPIC=%LOCALAPPDATA%\spicetify\spicetify.exe"
set "SPIC_CFG=%APPDATA%\spicetify"
set "SPOTIFY=%APPDATA%\Spotify\Spotify.exe"
set "SPICFLAGS="
set "SPICLOG=%TEMP%\spotify-repeat-lock-spicetify-install.log"
set "WT=0"

echo.
echo ==========================================
echo   安装 Spicetify 运行环境
echo ==========================================
echo.

if not exist "%SPOTIFY%" goto :no_spotify

echo [1/3] 检查 Spicetify...
if exist "%SPIC%" goto :spic_ready
where spicetify >nul 2>&1
if not errorlevel 1 (
  set "SPIC=spicetify"
  goto :spic_ready
)

echo       未找到 Spicetify，正在从 GitHub 官方仓库下载...
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; $ProgressPreference='SilentlyContinue'; [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; $r=Invoke-RestMethod -Uri 'https://api.github.com/repos/spicetify/cli/releases/latest' -Headers @{'User-Agent'='SpotifyRepeatLock'}; $v=$r.tag_name.TrimStart('v'); $a=if($env:PROCESSOR_ARCHITECTURE -eq 'ARM64'){'arm64'}else{'x64'}; $zip=[IO.Path]::Combine($env:TEMP,'spicetify.zip'); Invoke-WebRequest -UseBasicParsing -Uri ('https://github.com/spicetify/cli/releases/download/v'+$v+'/spicetify-'+$v+'-windows-'+$a+'.zip') -OutFile $zip; Expand-Archive -Path $zip -DestinationPath ([IO.Path]::Combine($env:LOCALAPPDATA,'spicetify')) -Force; Remove-Item $zip -Force -ErrorAction SilentlyContinue"
if errorlevel 1 goto :download_fail
if not exist "%SPIC%" goto :download_fail
echo       已下载并解压到 %LOCALAPPDATA%\spicetify
goto :spic_ready

:spic_ready
net session >nul 2>&1
if not errorlevel 1 set "SPICFLAGS=--bypass-admin"
echo       Spicetify 已就绪

echo [2/3] 初始化 Spotify 备份...
if exist "%SPIC_CFG%\Backup\xpui.spa" goto :backup_ok

echo       正在关闭 Spotify 并创建原始备份...
taskkill /IM Spotify.exe /F >nul 2>&1
:wait_spotify
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 goto :spotify_closed
set /a "WT+=1"
if %WT% GEQ 15 goto :spotify_closed
ping -n 2 127.0.0.1 >nul
goto :wait_spotify

:spotify_closed
"%SPIC%" %SPICFLAGS% backup > "%SPICLOG%" 2>&1
if errorlevel 1 goto :backup_fail
if not exist "%SPIC_CFG%\Backup\xpui.spa" goto :backup_fail
echo       已创建 Spotify 原始文件备份

:backup_ok
echo [3/3] 安装完成
echo.
echo ==========================================
echo   Spicetify 安装完成
echo ==========================================
echo   下一步：双击运行 install.bat 安装单曲循环锁定插件。
echo   提示：Spicetify 是第三方工具，非 Spotify 官方产品。
echo.
pause
exit /b 0

:no_spotify
echo [错误] 未检测到 Windows 桌面版 Spotify。
echo       请先安装 Spotify 并登录一次，然后重新运行本脚本。
echo       预期位置：%SPOTIFY%
echo.
pause
exit /b 1

:download_fail
echo [错误] Spicetify 下载或解压失败。
echo       请检查网络连接后重试；也可手动从 GitHub 的 spicetify/cli 项目 Releases 下载。
echo.
pause
exit /b 1

:backup_fail
echo [错误] 创建 Spotify 备份失败，详细日志：%SPICLOG%
echo       请确认 Spotify 已关闭且已安装官方 Windows 桌面版，然后重试。
echo.
pause
exit /b 1