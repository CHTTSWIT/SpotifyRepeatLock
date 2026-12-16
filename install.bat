@echo off
chcp 936 <nul >nul
setlocal EnableExtensions

set "ROOT=%~dp0"
set "EXT_SRC=%ROOT%extension\repeat-lock.js"
set "SPIC=%LOCALAPPDATA%\spicetify\spicetify.exe"
set "SPIC_CFG=%APPDATA%\spicetify"
set "EXT_DST=%SPIC_CFG%\Extensions\repeat-lock.js"
set "SPOTIFY=%APPDATA%\Spotify\Spotify.exe"
set "SPICFLAGS="
set "SPICLOG=%TEMP%\spotify-repeat-lock-install.log"
set "WT=0"
set "LANG="
set "LANG_NAME="
set "LANG_DISPLAY="
set "ENABLE_CONTROL="

:language_menu
set "LANG="
set "LANG_NAME="
set "LANG_DISPLAY="
echo.
echo ==========================================
echo   SpotifyRepeatLock
echo ==========================================
echo.
echo 请选择安装语言 / 請選擇安裝語言 / Please select a language:
echo   SZH - 简体中文
echo   TZH - 繁體中文
echo   EN  - English
echo.
set "LANG_INPUT="
set /p "LANG_INPUT=请输入 SZH / TZH / EN 并按回车 / Enter: "
if /i "%LANG_INPUT%"=="SZH" (
  set "LANG=SZH"
  set "LANG_NAME=简体中文"
  set "LANG_DISPLAY=SZH 简体中文"
)
if /i "%LANG_INPUT%"=="TZH" (
  set "LANG=TZH"
  set "LANG_NAME=繁體中文"
  set "LANG_DISPLAY=TZH 繁體中文"
)
if /i "%LANG_INPUT%"=="EN" (
  set "LANG=EN"
  set "LANG_NAME=English"
  set "LANG_DISPLAY=EN English"
)
if not defined LANG (
  echo.
  echo 输入无效，请重新选择。 / 輸入無效，請重新選擇。 / Invalid option, please try again.
  goto :language_menu
)
goto :confirm_lang

:confirm_lang
echo.
echo 您是否确认选择安装 %LANG_DISPLAY%版本？如果是请输入 Y，否则请输入 N
echo 您是否確認選擇安裝 %LANG_DISPLAY%版本？如果是請輸入 Y，否則請輸入 N
echo Are you sure you want to install the %LANG_DISPLAY% version? Enter Y to confirm, or N to go back.
set "CONFIRM_INPUT="
set /p "CONFIRM_INPUT=请输入 Y 或 N / 請輸入 Y 或 N / Enter Y or N: "
if /i "%CONFIRM_INPUT%"=="Y" goto :choose_control
if /i "%CONFIRM_INPUT%"=="N" goto :language_menu
echo.
echo 输入无效，请重新输入。 / 輸入無效，請重新輸入。 / Invalid option, please try again.
goto :confirm_lang

:choose_control
set "ENABLE_CONTROL="
echo.
echo 是否为下方播放控制栏的重复播放按钮启用二级锁定菜单？
echo 是否啟用下方播放控制列重複播放按鈕的二級鎖定選單？
echo Enable the two-level lock menu on the repeat button in the bottom playback bar?
echo   Y - 启用 / 啟用 / Enable
echo   N - 禁用 / 停用 / Disable
set "CONTROL_INPUT="
set /p "CONTROL_INPUT=请输入 Y 或 N / 請輸入 Y 或 N / Enter Y or N: "
if /i "%CONTROL_INPUT%"=="Y" (
  set "ENABLE_CONTROL=true"
  goto :load_messages
)
if /i "%CONTROL_INPUT%"=="N" (
  set "ENABLE_CONTROL=false"
  goto :load_messages
)
echo.
echo 输入无效，请重新输入。 / 輸入無效，請重新輸入。 / Invalid option, please try again.
goto :choose_control

:load_messages
if /i "%LANG%"=="SZH" goto :msg_szh
if /i "%LANG%"=="TZH" goto :msg_tzh
goto :msg_en

:msg_szh
set "MSG_TITLE=SpotifyRepeatLock - 安装插件"
set "MSG_HEADER=安装 循环模式锁定 插件"
set "MSG_CHECKING=[1/5] 检查 Spicetify 环境..."
set "MSG_NO_SPIC=      [错误] 未检测到 Spicetify。"
set "MSG_NO_SPIC_HINT=      请先运行 install-spicetify.bat 安装 Spicetify，然后再运行本脚本。"
set "MSG_SPIC_READY=      Spicetify 已就绪"
set "MSG_NO_SPOTIFY=      [错误] 未检测到 Windows 桌面版 Spotify。"
set "MSG_NO_SPOTIFY_HINT=      请先安装 Spotify，然后重新运行本脚本。"
set "MSG_NO_BACKUP=      [错误] 尚未初始化 Spicetify 备份。"
set "MSG_NO_BACKUP_HINT=      请先运行 install-spicetify.bat，完成后再运行本脚本。"
set "MSG_COPYING=[2/5] 复制扩展文件..."
set "MSG_COPIED=      已写入扩展文件：%EXT_DST%"
set "MSG_REGISTERING=[3/5] 注册扩展..."
set "MSG_REGISTERED=      已写入 Spicetify 扩展配置"
set "MSG_APPLYING=[4/5] 应用到 Spotify..."
set "MSG_APPLIED=      已注入 Spotify"
set "MSG_STARTING=[5/5] 启动 Spotify..."
set "MSG_DONE=  安装完成"
set "MSG_DONE_LANG=  安装语言：%LANG_DISPLAY%"
set "MSG_DONE_USAGE1=  在 Spotify 任意歌单或歌曲上点击右键："
set "MSG_DONE_USAGE2=  循环模式锁定：锁定单曲循环 / 锁定循环播放"
set "MSG_DONE_UNINSTALL=  以后如需卸载插件，请运行 uninstall.bat。"
set "MSG_ERR_MISSING_EXT=  [错误] 缺少 extension\repeat-lock.js，请完整解压项目后重新运行。"
set "MSG_ERR_COPY=      [错误] 复制扩展文件失败，请确认磁盘可写后重试。"
set "MSG_ERR_CONFIG=      [错误] 写入 Spicetify 扩展配置失败，详细日志：%SPICLOG%"
set "MSG_ERR_APPLY=      [错误] 应用 Spicetify 扩展失败，详细日志：%SPICLOG%"
set "MSG_ERR_APPLY_HINT=      请确认 Spotify 已关闭，然后重新运行本脚本。"
if "%ENABLE_CONTROL%"=="true" (
  set "MSG_DONE_CONTROL=  控制栏二级菜单：已启用"
  set "MSG_DONE_CONTROL_HINT=  在播放控制栏的循环按钮上点击右键，也可打开同一菜单。"
) else (
  set "MSG_DONE_CONTROL=  控制栏二级菜单：未启用"
  set "MSG_DONE_CONTROL_HINT=  如需启用，请重新运行 install.bat 并选择 Y。"
)
goto :run_install

:msg_tzh
set "MSG_TITLE=SpotifyRepeatLock - 安裝外掛"
set "MSG_HEADER=安裝 重複播放模式鎖定 外掛"
set "MSG_CHECKING=[1/5] 檢查 Spicetify 環境..."
set "MSG_NO_SPIC=      [錯誤] 未偵測到 Spicetify。"
set "MSG_NO_SPIC_HINT=      請先執行 install-spicetify.bat 安裝 Spicetify，然後再執行本指令碼。"
set "MSG_SPIC_READY=      Spicetify 已就緒"
set "MSG_NO_SPOTIFY=      [錯誤] 未偵測到 Windows 桌面版 Spotify。"
set "MSG_NO_SPOTIFY_HINT=      請先安裝 Spotify，然後重新執行本指令碼。"
set "MSG_NO_BACKUP=      [錯誤] 尚未初始化 Spicetify 備份。"
set "MSG_NO_BACKUP_HINT=      請先執行 install-spicetify.bat，完成後再執行本指令碼。"
set "MSG_COPYING=[2/5] 複製擴充檔案..."
set "MSG_COPIED=      已寫入擴充檔案：%EXT_DST%"
set "MSG_REGISTERING=[3/5] 註冊擴充功能..."
set "MSG_REGISTERED=      已寫入 Spicetify 擴充設定"
set "MSG_APPLYING=[4/5] 套用到 Spotify..."
set "MSG_APPLIED=      已注入 Spotify"
set "MSG_STARTING=[5/5] 啟動 Spotify..."
set "MSG_DONE=  安裝完成"
set "MSG_DONE_LANG=  安裝語言：%LANG_DISPLAY%"
set "MSG_DONE_USAGE1=  在 Spotify 任意歌單或歌曲上按右鍵："
set "MSG_DONE_USAGE2=  重複播放模式鎖定：鎖定單首重複播放 / 鎖定重複播放"
set "MSG_DONE_UNINSTALL=  之後如需移除外掛，請執行 uninstall.bat。"
set "MSG_ERR_MISSING_EXT=  [錯誤] 缺少 extension\repeat-lock.js，請完整解壓縮專案後重新執行。"
set "MSG_ERR_COPY=      [錯誤] 複製擴充檔案失敗，請確認磁碟可寫入後重試。"
set "MSG_ERR_CONFIG=      [錯誤] 寫入 Spicetify 擴充設定失敗，詳細記錄：%SPICLOG%"
set "MSG_ERR_APPLY=      [錯誤] 套用 Spicetify 擴充功能失敗，詳細記錄：%SPICLOG%"
set "MSG_ERR_APPLY_HINT=      請確認 Spotify 已關閉，然後重新執行本指令碼。"
if "%ENABLE_CONTROL%"=="true" (
  set "MSG_DONE_CONTROL=  控制列二級選單：已啟用"
  set "MSG_DONE_CONTROL_HINT=  在播放控制列的重複播放按鈕上按右鍵，也可開啟相同選單。"
) else (
  set "MSG_DONE_CONTROL=  控制列二級選單：未啟用"
  set "MSG_DONE_CONTROL_HINT=  如需啟用，請重新執行 install.bat 並選擇 Y。"
)
goto :run_install

:msg_en
set "MSG_TITLE=SpotifyRepeatLock - Install Plugin"
set "MSG_HEADER=Install Repeat Mode Lock Plugin"
set "MSG_CHECKING=[1/5] Checking Spicetify environment..."
set "MSG_NO_SPIC=      [Error] Spicetify was not found."
set "MSG_NO_SPIC_HINT=      Please run install-spicetify.bat first, then run this script again."
set "MSG_SPIC_READY=      Spicetify is ready"
set "MSG_NO_SPOTIFY=      [Error] Spotify for Windows was not found."
set "MSG_NO_SPOTIFY_HINT=      Please install Spotify first, then run this script again."
set "MSG_NO_BACKUP=      [Error] Spicetify backup has not been initialized."
set "MSG_NO_BACKUP_HINT=      Please run install-spicetify.bat first, then run this script again."
set "MSG_COPYING=[2/5] Copying extension file..."
set "MSG_COPIED=      Extension written to: %EXT_DST%"
set "MSG_REGISTERING=[3/5] Registering extension..."
set "MSG_REGISTERED=      Spicetify extension configuration updated"
set "MSG_APPLYING=[4/5] Applying to Spotify..."
set "MSG_APPLIED=      Spotify injected"
set "MSG_STARTING=[5/5] Starting Spotify..."
set "MSG_DONE=  Installation complete"
set "MSG_DONE_LANG=  Language: %LANG_DISPLAY%"
set "MSG_DONE_USAGE1=  Right-click any playlist, album, or track in Spotify:"
set "MSG_DONE_USAGE2=  Repeat mode lock: Lock repeat one / Lock repeat"
set "MSG_DONE_UNINSTALL=  To remove the plugin later, run uninstall.bat."
set "MSG_ERR_MISSING_EXT=  [Error] Missing extension\repeat-lock.js. Please extract the full project and try again."
set "MSG_ERR_COPY=      [Error] Failed to copy the extension file. Check that the disk is writable and try again."
set "MSG_ERR_CONFIG=      [Error] Failed to update Spicetify extension configuration. Log: %SPICLOG%"
set "MSG_ERR_APPLY=      [Error] Failed to apply the Spicetify extension. Log: %SPICLOG%"
set "MSG_ERR_APPLY_HINT=      Make sure Spotify is closed, then run this script again."
if "%ENABLE_CONTROL%"=="true" (
  set "MSG_DONE_CONTROL=  Playback bar menu: enabled"
  set "MSG_DONE_CONTROL_HINT=  Right-click the repeat button in the playback bar to open the same menu."
) else (
  set "MSG_DONE_CONTROL=  Playback bar menu: disabled"
  set "MSG_DONE_CONTROL_HINT=  Run install.bat again and choose Y to enable it."
)
goto :run_install

:run_install
title %MSG_TITLE%
echo.
echo ==========================================
echo   %MSG_HEADER%
echo ==========================================
echo.
if not exist "%EXT_SRC%" goto :missing_ext

echo %MSG_CHECKING%
if exist "%SPIC%" goto :spic_ok
where spicetify >nul 2>&1
if not errorlevel 1 (
  set "SPIC=spicetify"
  goto :spic_ok
)
echo %MSG_NO_SPIC%
echo %MSG_NO_SPIC_HINT%
echo.
pause
exit /b 1

:spic_ok
net session >nul 2>&1
if not errorlevel 1 set "SPICFLAGS=--bypass-admin"
if not exist "%SPOTIFY%" goto :no_spotify
if not exist "%SPIC_CFG%\Backup\xpui.spa" goto :no_backup
echo %MSG_SPIC_READY%

echo %MSG_COPYING%
if not exist "%SPIC_CFG%\Extensions" mkdir "%SPIC_CFG%\Extensions" >nul 2>&1
powershell -NoProfile -ExecutionPolicy Bypass -Command "$ErrorActionPreference='Stop'; $p=[IO.File]::ReadAllText($env:EXT_SRC,[Text.Encoding]::UTF8); $p=$p.Replace('__SRL_LANG__',$env:LANG).Replace('__SRL_CONTROL_MENU__',$env:ENABLE_CONTROL); [IO.File]::WriteAllText($env:EXT_DST,$p,(New-Object Text.UTF8Encoding($false)))"
if errorlevel 1 goto :copy_fail
if not exist "%EXT_DST%" goto :copy_fail
echo %MSG_COPIED%

echo %MSG_REGISTERING%
"%SPIC%" %SPICFLAGS% config extensions repeat-lock.js > "%SPICLOG%" 2>&1
if errorlevel 1 goto :config_fail
echo %MSG_REGISTERED%

echo %MSG_APPLYING%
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
echo %MSG_APPLIED%

echo %MSG_STARTING%
ping -n 2 127.0.0.1 >nul
tasklist /FI "IMAGENAME eq Spotify.exe" 2>nul | find /i "Spotify.exe" >nul
if errorlevel 1 if exist "%SPOTIFY%" start "" "%SPOTIFY%"

echo.
echo ==========================================
echo   %MSG_DONE%
echo ==========================================
echo %MSG_DONE_LANG%
echo %MSG_DONE_CONTROL%
echo %MSG_DONE_USAGE1%
echo %MSG_DONE_USAGE2%
echo %MSG_DONE_CONTROL_HINT%
echo %MSG_DONE_UNINSTALL%
echo.
pause
exit /b 0

:missing_ext
echo %MSG_ERR_MISSING_EXT%
echo.
pause
exit /b 1

:no_spotify
echo %MSG_NO_SPOTIFY%
echo %MSG_NO_SPOTIFY_HINT%
echo.
pause
exit /b 1

:no_backup
echo %MSG_NO_BACKUP%
echo %MSG_NO_BACKUP_HINT%
echo.
pause
exit /b 1

:copy_fail
echo %MSG_ERR_COPY%
echo.
pause
exit /b 1

:config_fail
echo %MSG_ERR_CONFIG%
echo.
pause
exit /b 1

:apply_fail
echo %MSG_ERR_APPLY%
echo %MSG_ERR_APPLY_HINT%
echo.
pause
exit /b 1