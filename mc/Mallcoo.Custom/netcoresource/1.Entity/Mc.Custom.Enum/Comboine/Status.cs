using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Coupons.CouponComboine
{
    public enum Status
    {
        None = 0,
        /// <summary>
        /// 生效中
        /// </summary>
        [Description("生效中")]
        Effective = 1,
        /// <summary>
        /// 待生效
        /// </summary>
        [Description("待生效")]
        ToBeEffective = 2,
        /// <summary>
        /// 已失效
        /// </summary>
        [Description("已失效")]
        Invalid = 3,
        /// <summary>
        /// 冻结
        /// </summary>
        [Description("冻结")]
        Freeze =4,
    }
}
