using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class IndexDataRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 类型 1|总微信粉丝数 2|积分使用数 3|券发放数 4|总会员卡数 5|车场缴费 6|团购
        /// </summary>
        public int Type { get; set; }

    }
}