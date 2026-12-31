namespace Mc.Tuan.Job.MqJobService.Contract
{
    public class PayOrderSharingResultNotify
    {
        /// <summary>
        /// 应用id
        /// </summary>
        public int PayTargetId { get; set; }

        /// <summary>
        /// 分账渠道单号
        /// </summary>
        public string ChannelShareOrderId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }


        /// <summary>
        /// 分账业务订单号，如果传入需要分账，如果业务需要关心分账结构，请务必传，否则随机生成
        /// </summary>
        public string ShareOrderNo { get; set; }

        /// <summary>
        /// 支付中心分账成功流水单号
        /// </summary>
        public string PayShareFlowId { get; set; }

        /// <summary>
        /// 支付中心分账单号
        /// </summary>
        public string PayShareOrderId { get; set; }

        /// <summary>
        /// 分账完成时间，格式为：yyyy-MM-dd HH:dd:ss
        /// </summary>
        public string ShareCompletedTime { get; set; }

        /// <summary>
        /// 分账状态 1：待分账，2：分账中，  3:分账成功，4：分账失败，5：待解冻 ,6:分账失败，自动重试
        /// </summary>
        public int ShareStatus { get; set; }

        /// <summary>
        /// 分账错误描述，冗余，暂时不提供分账失败状态
        /// </summary>
        public string ErrMsg { get; set; }

        /// <summary>
        /// 分账收款商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 分账收款商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 分账金额，分为单位
        /// </summary>
        public long Amount { get; set; }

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
    }
}
