using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupons.CouponComboine
{
    public enum ComboineType
    {
        None = 0,
        /// <summary>
        /// 叠加
        /// </summary>
        [Description("叠加")]
        Superimposed = 1,
        /// <summary>
        /// 累加
        /// </summary>
        [Description("累加")]
        Accumulation = 2,
    }
}
