using System;
using System.Collections.Generic;
using System.Globalization;

namespace Mc.Mall.MP.WebSite.AiTag
{
    internal static class ExcelAiTagParser
    {
        // 空单元格不产生标签变更：新增商户无标签，批量更新保留原有标签。
        internal static string Parse(string value, out List<string> tags)
        {
            tags = new List<string>();
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var parts = value.Split('/');
            if (parts.Length > 15)
            {
                return "AI标签最多设置15个";
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var part in parts)
            {
                var tag = part.Trim();
                if (tag.Length == 0 || tag.IndexOfAny(new[] { '\r', '\n', '\t' }) >= 0)
                {
                    return "AI标签格式不正确，请用/分隔且不要留空标签";
                }
                if (new StringInfo(tag).LengthInTextElements > 50)
                {
                    return "单个AI标签最多50个字";
                }
                if (!seen.Add(tag))
                {
                    return "AI标签不能重复";
                }
                tags.Add(tag);
            }
            return null;
        }
    }
}
