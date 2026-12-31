@echo off
REM 获取全局Git用户名
for /f "delims=" %%a in ('git config --global user.name') do set "GIT_USERNAME=%%a"

REM 检查是否获取到用户名
if not defined GIT_USERNAME (
    echo No global Git username found.
    exit /b 1
)

REM 使用用户名
echo Git username: %GIT_USERNAME%

:: 获取当前日期
for /f "delims=" %%I in ('powershell -Command "Get-Date -Format "yyyyMMdd""') do set TAG_NAME=release_%%I_%GIT_USERNAME%
:: 创建标签
echo TAG_NAME with %TAG_NAME%
git pull

:: 检查tag是否存在
git tag | findstr /B /C:"%TAG_NAME%" >nul 2>&1
:: 检查上一个命令的返回值
if %ERRORLEVEL% equ 0 (
    echo Tag %TAG_NAME% exists, deleting...
    git tag -d %TAG_NAME%
	git push --delete origin %TAG_NAME%
    if %ERRORLEVEL% neq 0 (
        echo Error: Failed to delete tag %TAG_NAME%.
        exit /b %ERRORLEVEL%
    )
) else (
    echo Tag %TAG_NAME% does not exist.
)

git tag %TAG_NAME%
git push origin %TAG_NAME%
echo Create New Tag %TAG_NAME%
pause