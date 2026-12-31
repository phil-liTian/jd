namespace Mc.Tuan.Job.MqJobService.Contract
{
    /// <summary>
    /// 支付中心完结分账单结果通知
    /// </summary>
    public class PayFinishOrderSharingResultNotify
    {
        /// <summary>
        /// MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 业务订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
        /// <summary>
        /// 应用id
        /// </summary>
        public int PayTargetId { get; set; }

        /// <summary>
        /// 渠道完结分账单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 业务完结分账单号，注意唯一
        /// </summary>
        public string ShareOrderNo { get; set; }

        /// <summary>
        /// 支付中心完结分账单号
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 完结分账时间，格式为：yyyy-MM-dd HH:dd:ss
        /// </summary>
        public string FinishSharingTime { get; set; }

        /// <summary>
        /// 完结分账状态  1:受理成功,2:处理中,3:分账成功,4:处理失败，已关单,5:异常,已关单
        /// </summary>
        public int FinishSharingStatus { get; set; }

        /// <summary>
        /// 错误描述，冗余，暂时不提供失败状态
        /// </summary>
        public string ErrMsg { get; set; }
    }
}
