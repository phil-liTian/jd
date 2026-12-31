using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models
{
    public class RefundOrderSearchModel : PageSearchModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long mallId { get; set; }
        /// <summary>
        /// 申请时间
        /// 开始时间
        /// </summary>
        public DateTime? startTime { get; set; }
        /// <summary>
        /// 申请时间
        /// 结束时间
        /// </summary>
        public DateTime? endTime { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string keyWord { get; set; }
        /// <summary>
        /// 退款时间
        /// 开始时间
        /// </summary>
        public DateTime? refundStartTime { get; set; } 
        /// <summary>
        /// 退款时间
        /// 结束时间
        /// </summary>
        public DateTime? refundEndTime { get; set; } 
        /// <summary>
        /// 退款单号
        /// </summary>
        public string refundNo { get; set; } 
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; } 
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; } 
       /// <summary>
       /// 订单支付方式
       /// </summary>
        public GiftPayType? giftPayType { get; set; } 
       /// <summary>
       /// 状态
       /// </summary>
        public RefundOrderStatus? status { get; set; }
    }
}