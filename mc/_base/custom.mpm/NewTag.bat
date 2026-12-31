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

REM 获取当前日期
for /f "delims=" %%D in ('powershell -Command "Get-Date -Format \"yyyyMMdd\""') do set "DATE_D=%%D"
for /f "delims=" %%M in ('powershell -Command "Get-Date -Format \"HHmmss\""') do set "DATE_M=%%M"
set TAG_NAME=release_%DATE_D%_%DATE_M%_%GIT_USERNAME%_joycity
REM 创建标签
echo 创建tag名称： %TAG_NAME%
git pull



REM 删除历史TAG
set TAG_NAME_PREX=release_%DATE_D%_%GIT_USERNAME%
REM 获取所有标签并过滤以指定前缀开头的标签
for /f "delims=" %%a in ('git tag') do (
    if /i "%%a" neq "" (
        :: 使用findstr检查tag名称中是否包含"release"
        echo %%a | findstr %TAG_NAME_PREX% > nul&&(
			echo Tag %%a exists, deleting...
			git tag -d %%a
			git push --delete origin %%a
		)
    )
)
git tag %TAG_NAME%
git push origin %TAG_NAME%
echo Create New Tag %TAG_NAME%
pause