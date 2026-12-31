using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace WuYue.BI.Enum
{
    public enum InOutType
    {
        [Description("正常进场")]
        NormalIn = 1,
        [Description("重复进场")]
        RepeatIn = 2,
        [Description("正常出场")]
        NormalOut = 3,
        [Description("重复出场")]
        RepeatOut = 4
    }


    public enum ParkingLotPlace
    {
        [Description("进口")]
        Enter = 1,

        [Description("出口")]
        Exit = 2
    }

    public enum ParkingType
    {
        [Description("临停")]
        TempStop = 1,

        [Description("月租")]
        MonthRent = 2,

        [Description("特殊车辆")]
        SpecialCar = 3
    }

    public enum Supplier
    {
        [Description("无")]
        None = 0,
        [Description("科拓")]
        KT = 1,
        [Description("帕客")]
        PK = 2,
        [Description("立方")]
        LF = 3,
        [Description("海康")]
        HK = 4,
    }

    public enum ParkingSort
    {
        [Description("总车位数")]
        ID = 0,
        [Description("总车位数")]
        TotalCount,
        [Description("空车位数")]
        EmptyCount,
        [Description("进场车次")]
        InCount,
        [Description("出场车次")]
        OutCount,
    }
}
