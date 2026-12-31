using System.ComponentModel;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 秒杀时段，每个时段长两个小时，枚举值为时段的开始时间，比如P0就是00:00-02:00，左闭右开，即>=0 && <2。
    /// </summary>
    public enum SeckillPeriod
    {
        [Description("00:00-02:00")]
        P0 = 0,

        [Description("02:00-04:00")]
        P2 = 2,

        [Description("04:00-06:00")]
        P4 = 4,

        [Description("06:00-08:00")]
        P6 = 6,

        [Description("08:00-10:00")]
        P8 = 8,

        [Description("10:00-12:00")]
        P10 = 10,

        [Description("12:00-14:00")]
        P12 = 12,

        [Description("14:00-16:00")]
        P14 = 14,

        [Description("16:00-18:00")]
        P16 = 16,

        [Description("18:00-20:00")]
        P18 = 18,

        [Description("20:00-22:00")]
        P20 = 20,

        [Description("22:00-24:00")]
        P22 = 22,

        [Description("无效的时段")]
        PNone=99,
    }
}
