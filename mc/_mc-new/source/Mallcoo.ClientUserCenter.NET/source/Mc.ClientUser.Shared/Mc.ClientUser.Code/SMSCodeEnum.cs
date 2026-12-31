using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        /// 短信发送服务异常
        /// </summary>
        [Description("短信发送服务异常")]
        SMSServiceErr = 2202,
        /// <summary>
        /// 验证码验证错误次数过多
        /// </summary>
        [Description("验证错误次数过多，请重新获取验证码")]
        VCodeErrExceedCheckNumber = 2203
    }
}
