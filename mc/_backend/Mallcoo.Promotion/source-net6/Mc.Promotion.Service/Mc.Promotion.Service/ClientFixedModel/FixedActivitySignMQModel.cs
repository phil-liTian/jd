using Mc.PromotionMQ.Client.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ClientFixedModel
{
    /// <summary>
    ///  活动报名消息实体
    /// </summary>
    public class FixedActivitySignMQModel : ActivitySignMQModel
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
