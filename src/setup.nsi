Unicode true
Name "MiniService 1.3 Beta"
OutFile "MiniService_Setup_1.3.exe"
InstallDir "$LOCALAPPDATA\MiniService"
RequestExecutionLevel user
Page instfiles
UninstPage uninstConfirm
UninstPage instfiles
LoadLanguageFile "${NSISDIR}/Contrib/Language files/English.nlf"
LoadLanguageFile "${NSISDIR}/Contrib/Language files/Russian.nlf"
Section
SetOutPath "$INSTDIR"
File "MiniService.exe"
WriteUninstaller "$INSTDIR\Uninstall.exe"
CreateShortcut "$DESKTOP\Mini Service.lnk" "$INSTDIR\MiniService.exe"
CreateShortcut "$SMPROGRAMS\Mini Service.lnk" "$INSTDIR\MiniService.exe"
WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\MiniService" "DisplayName" "MiniService 1.3 Beta"
WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\MiniService" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd
Section "Uninstall"
Delete "$DESKTOP\Mini Service.lnk"
Delete "$SMPROGRAMS\Mini Service.lnk"
Delete "$INSTDIR\MiniService.exe"
Delete "$INSTDIR\Uninstall.exe"
RMDir "$INSTDIR"
DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\MiniService"
SectionEnd
