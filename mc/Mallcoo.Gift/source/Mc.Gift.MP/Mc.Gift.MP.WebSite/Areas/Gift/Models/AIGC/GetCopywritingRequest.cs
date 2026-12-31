using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models.AIGC
{
    public class GetCopywritingRequest
    {
        public long  MallId { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 文案风格
        /// </summary>
        public string CopywritingStyle { get; set; }

        /// <summary>
        /// 标签
        /// </summary>
        public string Label { get; set; }
        /// <summary>
        /// 字数
        /// </summary>
        public long? WordNumber { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public long? PageSize { get; set; }
    }
}