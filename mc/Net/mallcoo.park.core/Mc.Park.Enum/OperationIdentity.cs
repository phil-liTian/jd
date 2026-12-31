using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 操作身份
    /// </summary>
    public enum OperationIdentity
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NIL = 0,

        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop = 1,

        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall = 2,
    }
}
