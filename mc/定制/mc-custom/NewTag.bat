@echo off
REM 获取全局Git用户名
for /f "delims=" %%a in ('git config --global user.name') do set "GIT_USERNAME=%%a"

REM 检查是否获取到用户名
if not defined GIT_USERNAME (
    echo No global Git username found.
    exit /b 1
)

REM 使用用户名
echo 当前Git用户名：%GIT_USERNAME%

for /f "tokens=*" %%b in ('git rev-parse --abbrev-ref HEAD') do set currentBranch=%%b
echo 当前分支：%currentBranch%

REM 获取当前日期
for /f "delims=" %%D in ('powershell -Command "Get-Date -Format \"yyyyMMdd\""') do set "DATE_D=%%D"
for /f "delims=" %%M in ('powershell -Command "Get-Date -Format \"HHmmss\""') do set "DATE_M=%%M"
set TAG_NAME=release_%DATE_D%_%DATE_M%_%GIT_USERNAME%
REM 创建标签
echo 创建tag名称： %TAG_NAME%
git pull


git tag %TAG_NAME%
git push origin %TAG_NAME%
echo Create New Tag %TAG_NAME%
pause