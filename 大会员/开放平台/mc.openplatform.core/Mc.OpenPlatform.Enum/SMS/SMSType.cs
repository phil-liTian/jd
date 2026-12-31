using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum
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
        /// 手机号码验证码
        /// </summary>
        [Description("手机号码验证码")]
        CheckPhoneNumber = 1,

        /// <summary>
        /// 积分明细验证码
        /// </summary>
        [Description("积分明细验证码")]
        CheckScoreRecord = 2,
    }
}
