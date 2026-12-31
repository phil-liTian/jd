$ErrorActionPreference = 'Stop'
$path = 'D:\JavaCode\Mallcoo.Custom\source\Mc.Custom.ClientApp\Mc.Custom.ClientApp.API.HostWeb\Controllers\LeaseController.cs'

# 通过 line index 替换法 - 加载所有行后修改第 42 行
$lines = [System.IO.File]::ReadAllLines($path, [System.Text.Encoding]::UTF8)
Write-Host ('Total lines: ' + $lines.Length)
Write-Host ('Line 41 (idx 41): ' + $lines[41])

# 查找以 "        /// " 开头并且后跟非中文且包含 mojibake 的行（在 LeaseItemsByUID 块前）
# 直接基于行号 41（即文件第 42 行）替换
$good = '        /// 租借物品信息（内部服务调用，无需用户Token校验，UID由入参传入）'

# 验证当前行是否包含我们需要替换的乱码（包含 "Token" 但不包含正常的"租借"两字 0x79DF 0x501F UTF8: e7 a7 9f e5 80 9f）
$normalCN = [System.Text.Encoding]::UTF8.GetString([byte[]](0xe7,0xa7,0x9f,0xe5,0x80,0x9f))
if ($lines[41].Contains('Token') -and -not $lines[41].Contains($normalCN)) {
    $lines[41] = $good
    # 写回，保留 UTF-8 BOM 和 CRLF
    $utf8Bom = New-Object System.Text.UTF8Encoding($true)
    $sb = New-Object System.Text.StringBuilder
    foreach ($l in $lines) {
        [void]$sb.Append($l)
        [void]$sb.Append("`r`n")
    }
    [System.IO.File]::WriteAllText($path, $sb.ToString(), $utf8Bom)
    Write-Host 'LINE 42 FIXED'
} else {
    Write-Host 'NO NEED OR ALREADY OK'
}