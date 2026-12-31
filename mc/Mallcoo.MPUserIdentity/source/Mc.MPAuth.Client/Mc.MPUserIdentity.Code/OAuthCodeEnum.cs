using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Code
{
    /// <summary>
    /// 第三方授权登录代码
    /// </summary>
    public enum OAuthCodeEnum
    {
        /// <summary>
        /// 没有权限
        /// </summary>        
        PermissionDenied = -199,

        /// <summary>
        /// 异常
        /// </summary>
        Error = -1,

        /// <summary>
        /// 成功
        /// </summary>
        Success = 1,

        /// <summary>
        /// AppID错误
        /// </summary>
        AppIdError = 2,

        /// <summary>
        /// 时间戳错误
        /// </summary>
        TimeStampError = 3,

        /// <summary>
        /// 签名字符串错误
        /// </summary>
        SignatureError = 4,

        /// <summary>
        /// 参数错误
        /// </summary>
        ParametersError = 5,

        /// <summary>
        /// Ticket错误
        /// </summary>
        TicketError = 6,

        /// <summary>
        /// Ticket过期
        /// </summary>
        TicketExpired = 7,
    }
}
