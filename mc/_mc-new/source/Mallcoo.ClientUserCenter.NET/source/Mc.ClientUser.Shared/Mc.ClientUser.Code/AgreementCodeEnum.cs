using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 协议Code（2401-2499）
    /// </summary>
    public enum AgreementCodeEnum
    {
        /// <summary>
        /// 用户确认协议与配置不匹配
        /// </summary>
        [Description("用户确认协议与配置不匹配")]
        UserConfirmationAgreementNotEqualsConfig = 2401,
        /// <summary>
        /// 协议需要强制确认
        /// </summary>
        [Description("协议需要强制确认")]
        NeedForcedConfirmationAgreement = 2402,
    }
}
