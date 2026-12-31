using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付平台类型
    /// </summary>
    public enum PayPlatformType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 微信
        /// </summary>
        [Description("微信")]
        WeChat = 1,

        /// <summary>
        /// 支付宝
        /// </summary>
        [Description("支付宝")]
        Alipay = 2,
    }
}
