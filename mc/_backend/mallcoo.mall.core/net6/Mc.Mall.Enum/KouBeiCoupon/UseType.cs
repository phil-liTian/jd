using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.KouBeiCoupon
{
    /// <summary>
    /// 核销方
    /// </summary>
    public enum UseType
    {
        /// <summary>
        /// 商场核销|1
        /// </summary>
        [Description("商场核销")]
        Mall = 1,
        /// <summary>
        /// 商户核销|2
        /// </summary>
        [Description("商户核销")]
        Shop = 2
    }
}
