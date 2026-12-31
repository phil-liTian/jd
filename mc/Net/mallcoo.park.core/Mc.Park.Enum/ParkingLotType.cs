using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 停车场类型
    /// 1为小区停车场、2为商圈停车场、3为路面停车场、4为园区停车场、5为写字楼停车场、6为私人停车场 
    /// </summary>
    public enum ParkingLotType
    {
        /// <summary>
        /// 商圈停车场
        /// </summary>
        [Description("商圈停车场")]
        MallParking = 2,
    }

    /// <summary>
    /// 停车场类型(1为地面，2为地下，3为路边)
    /// </summary>
    public enum ParkingType
    {

    }

    /// <summary>
    /// 缴费模式（1为停车卡缴费，2为物料缴费，3为中央缴费机） 
    /// </summary>
    public enum PaymentMode
    {

    }
}
