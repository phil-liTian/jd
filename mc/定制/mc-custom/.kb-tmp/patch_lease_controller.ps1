$ErrorActionPreference = 'Stop'
$path = 'D:\JavaCode\Mallcoo.Custom\source\Mc.Custom.ClientApp\Mc.Custom.ClientApp.API.HostWeb\Controllers\LeaseController.cs'
$content = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)

# 幂等检查：若已注入则跳过
if ($content.Contains('LeaseItemsByUID')) {
    Write-Host 'ALREADY PATCHED'
    return
}

# 使用唯一锚点字符串定位（不依赖完整空行）
$anchor = 'public async Task<LeaseItemsResponse> LeaseItems(LeaseItemsRequest request)'
$idx = $content.IndexOf($anchor)
if ($idx -lt 0) { Write-Host 'ANCHOR NOT FOUND'; return }

# 找到该方法体的闭合 } - 锚点行后的下一段 "        }"（结尾）
$searchStart = $idx
$closeIdx = $content.IndexOf("        }`r`n", $searchStart)
if ($closeIdx -lt 0) { Write-Host 'CLOSE BRACE NOT FOUND'; return }

$insertPos = $closeIdx + "        }`r`n".Length

$injection = "`r`n        /// <summary>`r`n        /// 租借物品信息（内部服务调用，无需用户Token校验，UID由入参传入）`r`n        /// </summary>`r`n        /// <param name=`"request`"></param>`r`n        /// <returns></returns>`r`n        [HttpPost]`r`n        public async Task<LeaseItemsResponse> LeaseItemsByUID(LeaseItemsByUIDRequest request)`r`n        {`r`n            return await LeaseService.GetLeaseItems(request, request.UID);`r`n        }`r`n"

$newContent = $content.Substring(0, $insertPos) + $injection + $content.Substring($insertPos)

$utf8Bom = New-Object System.Text.UTF8Encoding($true)
[System.IO.File]::WriteAllText($path, $newContent, $utf8Bom)
Write-Host 'PATCHED OK'