using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 短信验证码类型
    /// </summary>
    [Description("短信验证码类型")]
    public enum SMSType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 验证手机号码
        /// </summary>
        [Description("验证手机号码")]
        CheckPhoneNumber = 5,
    }
}
