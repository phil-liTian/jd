using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite
{
    /// <summary>
    /// 补券或退钱退积分退库存 结果描述
    /// </summary>
    public class PromotionErrModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 是否处理成功
        /// </summary>
        public bool IsDealWith { get; set; }

        /// <summary>
        /// 处理结果
        /// </summary>
        public string DealWithDesc { get; set; }

    }
}