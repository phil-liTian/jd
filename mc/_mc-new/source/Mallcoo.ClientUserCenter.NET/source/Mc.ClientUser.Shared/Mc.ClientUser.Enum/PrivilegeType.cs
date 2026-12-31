using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Enum
{
    /// <summary>
    /// 权益类型
    /// </summary>
    public enum PrivilegeType
    {
        /// <summary>
        /// 自动发放类权益
        /// </summary>
        Auto=1,

        /// <summary>
        /// 参与资格类权益
        /// </summary>
        Qualification=2,

        /// <summary>
        /// 展示类权益
        /// </summary>
        OnlyShow=3
    }
}
