namespace Mc.Tuan.API.ContractModel.Order
{
    public class CreateModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 支付单已创建
        /// </summary>
        public bool PayOrderCreated { get; set; }
        /// <summary>
        /// 图形验证码
        /// </summary>
        public string Captch { get; set; }
        /// <summary>
        /// 图形验证码Key
        /// </summary>
        public string CaptchKey { get; set; }

        /// <summary>
        /// 全积分支付
        /// </summary>
        public bool IsFullScorePayment { get; set; }

        /// <summary>
        /// 支付中心订单号
        /// </summary>
        public string PayOrderId { get; set; }
    }

    /// <summary>
    /// 创建响应
    /// </summary>
    public class CreateResponse : ResponseModel<CreateModel>
    {
       
    }
}
