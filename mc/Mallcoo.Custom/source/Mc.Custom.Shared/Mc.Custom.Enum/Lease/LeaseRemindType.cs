using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Lease
{
    public enum LeaseRemindType
    {
        /// <summary>
        /// 待出借
        /// </summary>
        [Description("待出借")]
        WaitLend = 1,
        /// <summary>
        /// 待归还
        /// </summary>
        [Description("待归还")]
        WaitRemand = 2,
        /// <summary>
        /// 已归还
        /// </summary>
        [Description("已归还")]
        Remand = 3,
    }
}
