using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Models
{
    /// <summary>
    /// 团购营销活动机会限购列表请求体
    /// </summary>
    public class GetLimitChanceActivityListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 营销活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否分页
        /// </summary>
        public bool paging { get; set; }
        /// <summary>
        /// pageIndex
        /// </summary>
        public int? pageIndex { get; set; }
        /// <summary>
        /// pageSize
        /// </summary>
        public int? pageSize { get; set; }

        public GetLimitChanceActivityListRequest()
        {
            pageIndex = 1;
            pageSize = 10;
            paging = true;//默认分页
        }
    }
}