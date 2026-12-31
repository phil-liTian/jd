using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Code
{
    /// <summary>
    /// 2501-2600
    /// </summary>
    public enum UserCodeEnum
    {
        /// <summary>
        /// 暂不支持使用该国家/地区手机号，您可使用其他号码重试。
        /// </summary>
        [Description("暂不支持使用该国家/地区手机号，您可使用其他号码重试。")]
        NotGlobalPhoneRegister = 2501,

        /// <summary>
        /// 
        /// </summary>
        [Description("暂不支持使用该国家/地区手机号，您可使用其他号码重试。")]
        GetNotUserId = 2502,

    }
}
