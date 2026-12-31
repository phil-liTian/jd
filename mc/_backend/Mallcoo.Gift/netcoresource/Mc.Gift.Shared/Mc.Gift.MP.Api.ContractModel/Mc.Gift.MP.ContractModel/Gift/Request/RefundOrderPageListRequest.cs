using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class RefundOrderPageListRequest: BasePageRequest
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 申请时间
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 申请时间
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string KeyWord { get; set; }
        /// <summary>
        /// 退款时间
        /// 开始时间
        /// </summary>
        public DateTime? RefundStartTime { get; set; }
        /// <summary>
        /// 退款时间
        /// 结束时间
        /// </summary>
        public DateTime? RefundEndTime { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 订单支付方式
        /// </summary>
        public GiftPayType? GiftPayType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public RefundOrderStatus? Status { get; set; }
    }
}
