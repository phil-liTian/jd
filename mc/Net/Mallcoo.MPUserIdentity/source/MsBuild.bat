set fdir=%WINDIR%\Microsoft.NET\Framework64

if not exist %fdir% (
	set fdir=%WINDIR%\Microsoft.NET\Framework
)

set msbuild="C:\Program Files (x86)\MSBuild\14.0\Bin\msbuild.exe"
%msbuild% Mc.OpenPlatform.OAuth/Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb/Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.csproj /t:Clean;Rebuild /p:Configuration=Release;VisualStudioVersion=12.0;OutputPath="..\..\lib\net45"
pause