using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.SVC
{
    public enum RechargeStatus
    {
        /// <summary>
        /// 待充值|1
        /// </summary>
        WaitRecharge = 1,

        /// <summary>
        /// 已充值|2
        /// </summary>
        Recharged = 2,

        /// <summary>
        /// 充值失败|-2
        /// </summary>
        RechargeFail =-2
    }
}
