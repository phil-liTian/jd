using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum.EventUnit
{
    /// <summary>
    /// 事件单元类型
    /// </summary>
    public enum EventUnitType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        NIL = 0,

        /// <summary>
        /// 绑定车辆
        /// </summary>
        [Description("绑定车辆")]
        BindCar = 1,

        /// <summary>
        /// 解绑车辆
        /// </summary>
        [Description("解绑车辆")]
        UnbindCar = 2,

        /// <summary>
        /// 缴费账单通知
        /// </summary>
        [Description("缴费账单通知")]
        OrderSuccess = 3,

        /// <summary>
        /// 车辆入场
        /// </summary>
        [Description("车辆入场")]
        CarIn = 4,

        /// <summary>
        /// 车辆出场
        /// </summary>
        [Description("车辆出场")]
        CarOut = 5,
    }
}
