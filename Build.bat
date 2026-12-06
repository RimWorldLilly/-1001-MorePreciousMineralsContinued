@echo off
setlocal
cd /d "%~dp0"

where dotnet >nul 2>&1
if errorlevel 1 (
    echo ERROR: .NET SDK 10 is required to build this mod.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

dotnet --list-sdks | findstr /R "^10\." >nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10 was not found.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

rem Paths are relative to this Build.bat file.
set "GAME_ROOT=..\.."
set "HARMONY_PATH=%GAME_ROOT%\..\..\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll"

if not exist "%GAME_ROOT%\Assembly-CSharp.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\Assembly-CSharp.dll".
    echo Expected the RimWorld installation two levels above this mod folder.
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%GAME_ROOT%\UnityStubs.dll" (
    echo ERROR: Could not find "%GAME_ROOT%\UnityStubs.dll".
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

if not exist "%HARMONY_PATH%" (
    echo ERROR: Could not find "%HARMONY_PATH%".
    set "BUILD_EXIT_CODE=1"
    goto :finish
)

rem Remove local build caches before compiling.
if exist "Source\bin" rd /s /q "Source\bin"
if exist "Source\obj" rd /s /q "Source\obj"

dotnet build "Source\Mod.csproj" --configuration Release --nologo /p:GameRoot="%GAME_ROOT%" /p:HarmonyPath="%HARMONY_PATH%"
set "BUILD_EXIT_CODE=%ERRORLEVEL%"

:finish
rem Keep generated intermediate files out of the mod repository.
if exist "Source\bin" rd /s /q "Source\bin"
if exist "Source\obj" rd /s /q "Source\obj"

if "%BUILD_EXIT_CODE%"=="0" (
    echo.
    echo Build succeeded: "Assemblies\[1001]MorePreciousMineralsContinued.dll"
) else (
    echo Build failed with exit code %BUILD_EXIT_CODE%.
)
exit /b %BUILD_EXIT_CODE%
