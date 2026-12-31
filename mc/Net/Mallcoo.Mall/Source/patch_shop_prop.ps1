$path = 'd:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.Mall.Entity\Mall\Shop.cs'
$enc = [System.Text.Encoding]::UTF8

$lines = [System.IO.File]::ReadAllLines($path, $enc)

$zh_title   = [char]0x6D88+[char]0x8D39+[char]0x52A9+[char]0x624B+[char]0x914D+[char]0x7F6E  # 消费助手配置
$zh_config  = "AI${zh_title}"

# Insert after line index 225 (0-based: 224), which is "#endregion" inside Shop class
$insertAfter = 225  # 0-based index of "#endregion" line inside #region 废弃 (insert AFTER it)

$newLines = New-Object System.Collections.Generic.List[string]
for ($i = 0; $i -lt $lines.Count; $i++) {
    $newLines.Add($lines[$i])
    if ($i -eq $insertAfter) {
        $newLines.Add("")
        $newLines.Add("        /// <summary>")
        $newLines.Add("        /// $zh_config")
        $newLines.Add("        /// </summary>")
        $newLines.Add("        public AiAssistantConfig AiAssistantConfig { get; set; }")
    }
}

[System.IO.File]::WriteAllLines($path, $newLines, $enc)
Write-Host "Done. Lines: $($newLines.Count)"