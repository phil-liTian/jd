using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System
{
    public static partial class ExtendHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="tag">标签名称 span a</param>
        /// <param name="class">class名称</param>
        /// <returns></returns>
        public static HtmlNode ToNodeByClass(this  HtmlDocument doc, string tag, string @class)
        {
            var xpath = "//" + tag + "[@class='" + @class + "']";
            var node = doc.DocumentNode.SelectSingleNode(xpath);
            if (node == null)
            {
                throw new Exception("节点不存在xpath:" + xpath);
            }
            return node;
        }

        public static HtmlNode ToNodeByAttr(this  HtmlDocument doc, string tag, string attr)
        {
            var xpath = "//" + tag + "[@" + attr + "]";
            var node = doc.DocumentNode.SelectSingleNode(xpath); 
            if (node == null)
            {
                throw new Exception("节点不存在xpath:" + xpath);
            }
            return node;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="tag">标签名称 span a</param>
        /// <param name="class">class名称</param>
        /// <returns></returns>
        public static List<HtmlNode> ToNodesByClass(this  HtmlDocument doc, string tag, string @class)
        {
            return doc.DocumentNode.SelectNodes("//" + tag + "[@class='" + @class + "']").Elements().ToList();
        }

        public static List<HtmlNode> ToNodesByTag(this  HtmlDocument doc, string tag)
        {
            return doc.DocumentNode.SelectNodes("//" + tag).ToList();
        }
    }
}
