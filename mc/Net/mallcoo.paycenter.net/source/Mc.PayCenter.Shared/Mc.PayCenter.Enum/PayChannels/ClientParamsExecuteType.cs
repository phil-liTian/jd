using System.ComponentModel;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 前端处理数据的方式
    /// </summary>
    public enum ClientParamsExecuteType
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// Url跳转
        /// </summary>
        [Description("Url跳转")]
        UrlNavigate = 1,
        /// <summary>
        /// 页面提交
        /// </summary>
        [Description("页面提交")]
        HtmlPost = 2,
        /// <summary>
        ///微信JDK
        /// </summary>
        [Description("微信JDK")]
        JsSDKWx=3,
        /// <summary>
        /// 支付宝JDK
        /// </summary>
        [Description("支付宝JDK")]
        JsSDKAli=4,
    }
}
