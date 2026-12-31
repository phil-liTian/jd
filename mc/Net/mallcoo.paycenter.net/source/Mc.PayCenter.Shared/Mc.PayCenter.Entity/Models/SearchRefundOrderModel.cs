using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity.Models
{
    /// <summary>
    /// 退款单查询实体
    /// </summary>
    public class SearchRefundOrderModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallID { get; set; }

        /// <summary>
        /// key
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundState RefundState { get; set; }

        /// <summary>
        /// 退款渠道
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 退款类型
        /// </summary>
        public RefundType RefundType { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }


        /// <summary>
        /// 业务系统退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 业务系统订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付渠道退款单号
        /// </summary>
        public string RefundTransaction { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartCreateTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndCreateTime { get; set; }
    }
}
