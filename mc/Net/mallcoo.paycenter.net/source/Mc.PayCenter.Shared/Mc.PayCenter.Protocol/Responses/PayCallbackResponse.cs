namespace Mc.PayCenter.Protocol

{
    /// <summary>
    /// 支付回调返回参数
    /// </summary>
    public class PayCallbackResponse
    {
        /// <summary>
        /// 通知返回内容
        /// </summary>
        public string NotifyBackContent { get; set; }

        /// <summary>
        /// 通知返回类型
        /// </summary>
        public int NotifyBackType { get; set; }

        /// <summary>
        /// Http协议状态码
        /// </summary>
        public int HttpStatusCode { get; set; }
    }
}
