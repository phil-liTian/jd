using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.MemberPro.Enum.Member
{
    /// <summary>
    /// 实名认证配置类型
    /// </summary>
    public enum CheckIdCardType
    {
        /// <summary>
        /// 0 | 无意义
        /// </summary>
        None = 0,

        /// <summary>
        /// 1 | 仅在订单校验实名信息正确性
        /// </summary>
        OnlyVerifyForOrder = 1,

        /// <summary>
        /// 2 | 校验实名信息正确性及用户身份唯一绑定关系
        /// </summary>
        VerifyForMember = 2,
    }
}
