using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Code
{
    public static class XmlHelper
    {
        /// <summary>
        /// 获取XML中的指定内容 异常、默认返回空
        /// </summary>
        /// <param name="content"></param>
        /// <param name="path"></param>
        /// <returns></returns>
        public static string GetXmlString(this string content, string path)
        {
            try
            {
                var resultPath = "";
                if (path.Contains("{0}"))
                {
                    var p = path.Replace("{0}", ".*?");
                    var regex = new System.Text.RegularExpressions.Regex(p);
                    var match = regex.Match(content);
                    var t = match.Value.Substring(match.Value.IndexOf(">") + 1);
                    resultPath = t.Substring(0, t.IndexOf("<"));
                }
                else
                {
                    var tag = "<" + path + ">";
                    var tag1 = "</" + path + ">";
                    var regex = new System.Text.RegularExpressions.Regex(tag + ".*?" + tag1);
                    var match = regex.Match(content);
                    resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    if (string.IsNullOrWhiteSpace(resultPath))
                    {
                        regex = new System.Text.RegularExpressions.Regex(tag + @"[\w\W]*" + tag1);
                        match = regex.Match(content);
                        resultPath = match.Value.Replace(tag, "").Replace(tag1, "");
                    }
                }
                return resultPath;
            }
            catch (Exception)
            {
                return "";
            }
        }
    }
}
