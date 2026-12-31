using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.Parking
{
    public enum ParkingReservationNotifyType
    {
        /// <summary>
        /// 预约成功
        /// </summary>
        [Description("预约成功")]
        Success = 1,
        /// <summary>
        /// 预约延长
        /// </summary>
        [Description("预约延长")]
        Renew = 2,
        /// <summary>
        /// 取消预约
        /// </summary>
        [Description("取消预约")]
        Cancel = 3
    }
}
