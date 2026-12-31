using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    public enum XTDDevShopStatus
    {
        /// <summary>
        /// 未确认|0
        /// </summary>
        [Description("未确认")]
        UnConfirm= 0,

        /// <summary>
        /// 已确认|1
        /// </summary>
        [Description("已确认")]
        Confirmed = 1
    }
}
