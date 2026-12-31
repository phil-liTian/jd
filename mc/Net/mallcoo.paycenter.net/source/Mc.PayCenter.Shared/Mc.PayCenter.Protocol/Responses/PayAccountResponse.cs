namespace Mc.PayCenter.Protocol.Responses
{
    /// <summary>
    /// 支付账号
    /// </summary>
    public class PayAccountResponse
    {
        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// App秘钥
        /// </summary>
        public string Secret { get; set; }
        /// <summary>
        /// 第三方授权
        /// </summary>
        public bool Authed { get; set; }
        /// <summary>
        /// 授权到猫酷的appid
        /// </summary>
        public string SubMpAppId { get; set; }
    }
}
