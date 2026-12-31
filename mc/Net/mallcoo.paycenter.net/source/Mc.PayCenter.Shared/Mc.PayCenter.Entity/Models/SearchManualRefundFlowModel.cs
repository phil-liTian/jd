namespace Mc.PayCenter.Entity.Models
{
    public class SearchManualRefundFlowModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public int MallID { get; set; }

        /// <summary>
        /// 手动退款单号
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 支付单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方单号
        /// </summary>
        public string RefundTransactionId { get; set; }

        /// <summary>
        /// 退款账号
        /// </summary>
        public string RefundSeller { get; set; }

    }
}
