$ErrorActionPreference = 'Stop'
$path = 'D:\JavaCode\Mallcoo.Custom\source\Mc.Custom.Shared\Mc.Custom.ClientApp.Service.ContractModel\Lease\LeaseModel.cs'
$content = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)

if ($content.Contains('class LeaseItemsByUIDRequest')) {
    Write-Host 'ALREADY EXISTS'
    return
}

$anchor = "    public class LeaseItemRequest : RequestModel`r`n    {"
$idx = $content.IndexOf($anchor)
if ($idx -lt 0) { Write-Host 'ANCHOR NOT FOUND'; return }

$injection = @"
    /// <summary>
    /// 租借物品信息（内部服务调用，UID 由入参传入，不依赖登录 Token）
    /// </summary>
    public class LeaseItemsByUIDRequest : LeaseItemsRequest
    {
        public long UID { get; set; }
    }

"@

$newContent = $content.Substring(0, $idx) + $injection + $content.Substring($idx)
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
[System.IO.File]::WriteAllText($path, $newContent, $utf8Bom)
Write-Host 'INSERTED'