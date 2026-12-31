using System.ComponentModel;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// （2201-2250）
    /// </summary>
    public enum SMSCodeEnum
    {
        /// <summary>
        /// 验证码不存在或已过期
        /// </summary>
        [Description("验证码不存在或已过期")]
        VCodeIsNullOrExpried = 2201,
        /// <summary>
        /// 短信通道发送失败（对外统一文案，不透传通道细节）
        /// </summary>
        [Description("验证码发送失败")]
        SMSServiceErr = 2202,
        /// <summary>
        /// 验证码验证错误次数过多
        /// </summary>
        [Description("验证错误次数过多，请重新获取验证码")]
        VCodeErrExceedCheckNumber = 2203,
        /// <summary>
        /// 跨用途短窗发送过于频繁（Redis win，不区分 SMSType）
        /// </summary>
        [Description("发送过于频繁，请稍后再试")]
        VCodeSendTooFrequent = 2204,
        /// <summary>
        /// 自然日发送已达上限（Mongo day）
        /// </summary>
        [Description("今日验证码发送已达上限")]
        VCodeSendDailyLimit = 2205,
        /// <summary>
        /// 发码前置校验异常（如日额存储不可用），不暴露内部细节
        /// </summary>
        [Description("发送失败，请稍后再试")]
        VCodeSendFailed = 2206,
        /// <summary>
        /// 同用途发码间隔不足（同一 MallID+Mobile+SMSType，既有 60s 限制）
        /// </summary>
        [Description("请60s后再试")]
        VCodeSendCooldown = 2207,
    }
}
