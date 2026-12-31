using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.Upgrade
{
    public enum AmountType
    {
        /// <summary>
        /// 任意金额
        /// </summary>
        [Description("任意金额")]
        Unlimited = 0,

        /// <summary>
        /// 指定金额
        /// </summary>
        [Description("指定金额")]
        Assign = 1,
    }
}
