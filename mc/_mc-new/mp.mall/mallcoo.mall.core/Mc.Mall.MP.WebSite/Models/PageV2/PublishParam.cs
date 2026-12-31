using Mc.Mall.Enum.PageBuild;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 发布入参
    /// </summary>
    public class PublishParam
    {
        /// <summary>
        /// 页面ID
        /// </summary>
        public long PageID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        ///// <summary>
        ///// 发布的应用
        ///// </summary>
        //public string PageGUID { get; set; }

        /// <summary>
        /// HTML数据
        /// </summary>
        public string HtmlListData { get; set; }

        /// <summary>
        /// 确认发布的发布应用
        /// </summary>
        public List<string> PublishApplication { get; set; }

        /// <summary>
        /// 发布选择的页面类型
        /// </summary>
        public PageType PageType { get; set; }

    }
}