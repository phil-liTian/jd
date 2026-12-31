using System.ComponentModel;
namespace Mc.OpenPlatform.Code
{
    /// <summary>
    /// 第三方授权登录代码
    /// </summary>
    public enum OAuthCodeEnum
    {
        /// <summary>
        /// 没有权限
        /// </summary>        
        [Description("没有权限")]
        PermissionDenied = -199,

        /// <summary>
        /// 异常
        /// </summary>
        [Description("异常")]
        Error = -1,

        /// <summary>
        /// 成功
        /// </summary>
        [Description("成功")]
        Success = 1,

        /// <summary>
        /// AppID错误
        /// </summary>
        [Description("AppID错误")]
        AppIdError = 2,

        /// <summary>
        /// 时间戳错误
        /// </summary>
        [Description("时间戳错误")]
        TimeStampError = 3,

        /// <summary>
        /// 解密失败
        /// </summary>
        [Description("解密失败")]
        DecryptError = 4,

        /// <summary>
        /// 服务器错误
        /// </summary>
        [Description("服务器错误")]
        ServersError = 5,

        /// <summary>
        /// Ticket错误
        /// </summary>
        [Description("Ticket错误")]
        TicketError = 6,

        /// <summary>
        /// Ticket过期
        /// </summary>
        [Description("Ticket过期")]
        TicketExpired = 7,

        /// <summary>
        /// Ticket创建失败
        /// </summary>
        [Description("Ticket创建失败")]
        TicketCreationFailed = 8,

        /// <summary>
        /// Ticket刷新失败
        /// </summary>
        [Description("Ticket刷新失败")]
        TicketRefreshFailed = 9,

        /// <summary>
        /// 请求或回调域名非法,作用域错误
        /// </summary>
        [Description("请求或回调域名非法,作用域错误")]
        ScopeError = 10,

        /// <summary>
        /// 入参错误
        /// </summary>
        [Description("入参错误")]
        ParameterError = 11,

        /// <summary>
        /// Token错误
        /// </summary>
        [Description("Token错误")]
        TokenError = 12,
    }
}
