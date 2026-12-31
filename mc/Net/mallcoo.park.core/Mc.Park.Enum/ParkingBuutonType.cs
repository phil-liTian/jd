using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 停车功能按钮类型
    /// </summary>
    public enum ParkingBuutonType
    {
        /// <summary>
        /// 缴费 | 1
        /// </summary>
        [Description("缴费")]
        Payed = 0,

        /// <summary>
        /// 记住车位 | 2
        /// </summary>
        [Description("记住车位")]
        RememberParking = 1,

        /// <summary>
        /// 寻车 | 3
        /// </summary>
        [Description("寻车")]
        SearchCar = 2,

        /// <summary>
        /// 预定车位 | 4
        /// </summary>
        [Description("预定车位")]
        ParkingReserve = 5,

        /// <summary>
        /// 自定义链接 | 5
        /// </summary>
        [Description("自定义链接")]
        ParkingCustom = 3,

        /// <summary>
        /// 车辆管理 | 6
        /// </summary>
        [Description("车辆管理")]
        ParkingManager = 4,

        /// <summary>
        /// 缴费记录 | 7
        /// </summary>
        [Description("缴费记录")]
        ParkingFeeOrder = 6,
    }
}
