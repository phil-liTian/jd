using System.ComponentModel;

namespace Mc.InvoiceCenter.Enum
{
    /// <summary>
    /// 业务类型
    /// </summary>
    public enum BusinessType
    {
        /// <summary>
        /// 停车场
        /// </summary>
        [Description("停车场")]
        ParkingLot = 1,

        /// <summary>
        /// 积分项目
        /// </summary>
        [Description("积分商城")]
        IntegralMall = 2,

        /// <summary>
        /// 商户购券
        /// </summary>
        [Description("商户购券")]
        MerchantCoupon = 3,

        /// <summary>
        /// 月租车
        /// </summary>
        [Description("月租车")]
        MonthlyCar = 4,

        /// <summary>
        /// 电商公共库开票
        /// </summary>
        [Description("电商公共库开票")]
        ECPL = 5,

        /// <summary>
        /// 活动
        /// </summary>
        [Description("活动")]
        Activity = 6,

        /// <summary>
        /// 电商自营
        /// </summary>
        [Description("电商自营")]
        ECSelf = 7,

        /// <summary>
        /// 商圈收付通手续费
        /// </summary>
        [Description("商圈收付通手续费")]
        BDCAP= 8,
    }
}
