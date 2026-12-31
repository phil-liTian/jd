using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Parking
{
    public enum ParkingReservationPayMethod
    {
        /// <summary>
        /// 无效
        /// </summary>
        [Description("无效")]
        none = 0,
        /// <summary>
        /// 金额
        /// </summary>
        [Description("金额")]
        Amount = 1,
        /// <summary>
        /// 积分
        /// </summary>
        [Description("积分")]
        Bonus = 2
    }
}
