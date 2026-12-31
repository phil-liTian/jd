$path = 'd:\work\Mallcoo.SharedModel\source\Mc.Entity\Mc.Mall.Entity\Mall\Shop.cs'
$enc = [System.Text.Encoding]::UTF8

$content = $enc.GetString([System.IO.File]::ReadAllBytes($path))

# File ends with "    #endregion\r\n}"
# Remove only the last "}" (the namespace closing brace), keep preceding newline intact
$lastBrace = $content.LastIndexOf('}')
$content = $content.Substring(0, $lastBrace)

# Build new class using char codes to avoid encoding issues in script file
$zh_title   = [char]0x6D88+[char]0x8D39+[char]0x52A9+[char]0x624B+[char]0x914D+[char]0x7F6E  # 消费助手配置
$zh_ch_type = [char]0x6E20+[char]0x9053+[char]0x7C7B+[char]0x578B+[char]0xFF1A               # 渠道类型：
$zh_dianping= [char]0x5927+[char]0x4F17+[char]0x70B9+[char]0x8BC4                            # 大众点评
$zh_optional= [char]0xFF08+[char]0x9009+[char]0x586B+[char]0xFF09                            # （选填）
$zh_url_desc= [char]0x8C03+[char]0x7528+"URL"                                                 # 调用URL

$nl = "`r`n"

$append  = "    /// <summary>$nl    /// AI$zh_title$nl    /// </summary>$nl"
$append += "    [BsonIgnoreExtraElements]$nl    public class AiAssistantConfig$nl    {$nl"
$append += "        /// <summary>$nl        /// ${zh_ch_type}1=$zh_dianping$nl        /// </summary>$nl"
$append += "        public int ChannelType { get; set; }$nl$nl"
$append += "        /// <summary>$nl        /// AppID$zh_optional$nl        /// </summary>$nl"
$append += "        public string AppID { get; set; }$nl$nl"
$append += "        /// <summary>$nl        /// $zh_url_desc$zh_optional$nl        /// </summary>$nl"
$append += "        public string Url { get; set; }$nl"
$append += "    }$nl}$nl"

$result = $content + $append

[System.IO.File]::WriteAllText($path, $result, $enc)
Write-Host "Done. Lines: $(($result -split '\n').Count)"