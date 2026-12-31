using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Enum
{
    /// <summary>
    /// 限制库存类型
    /// </summary>
    public enum LimitStockType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("不限购")]
        None =0,
        /// <summary>
        /// 每日
        /// </summary>
        [Description("每日")]
        Everyday,
        /// <summary>
        /// 每周
        /// </summary>
        [Description("每周")]
        Weekly,
        /// <summary>
        /// 每月
        /// </summary>
        [Description("每月")]
        Monthly,
    }
}
