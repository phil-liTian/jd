using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    public class PromotionReceiveModel
    {
        public long MallID { get; set; }

        public long PromotionID { get; set; }

        public string UserMobile { get; set; }

        public string UserName { get; set; }

        public int ReceiveStatus { get; set; }

        public DateTime? StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string JsFunc { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    ///  活动报名消息实体
    /// </summary>
    public class FixedActivitySignMQModel : PromotionMQ.Client.Model.ActivitySignMQModel
    {
        /// <summary>
        ///  本次报名人数
        /// </summary>
        public int SignedCount { get; set; }
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public string BusinessTaskID { get; set; }
        /// <summary>
        /// 分享人ID
        /// </summary>
        public long BusinessShareID { get; set; } = 0;
    }
}