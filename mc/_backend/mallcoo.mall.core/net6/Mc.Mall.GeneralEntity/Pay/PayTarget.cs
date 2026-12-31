using System.ComponentModel;

namespace Mc.Mall.GeneralEntity.Pay
{
    /// <summary>
    /// 支付对象(电影|1,会员卡|2,团购|3,特卖|4,停车费|5,7|预付卡,1000|电商平台MMall)
    /// </summary>
    public enum PayTarget
    {
        /// <summary>
        /// 电影(订单以"1"打头,1000000000001)|1
        /// </summary>
		[Description("电影")]
        Cinema = 1,

        /// <summary>
        /// 会员卡(订单以"29"打头,2900000000001)|2
        /// </summary>
        [Description("会员卡")]
        CinemaCard = 2,

        /// <summary>
        /// 团购(订单以"3"打头,3000000000001)|3
        /// </summary>
        [Description("团购")]
        Groupon = 3,

        /// <summary>
        /// 特卖(订单以"4"打头,4000000000001)|4
        /// </summary>
        [Description("特卖")]
        Product = 4,

        /// <summary>
        /// 停车费(订单以"5"打头,5000000000001)|5
        /// </summary>
        [Description("停车费")]
        ParkFee = 5,

        /// <summary>
        /// 预付卡(订单以"7"打头,7000000000001)|7
        /// </summary>
		[Description("预付卡")]
        PrepaidCard = 7,

        /// <summary>
        /// 拍卖押金(订单以"8"打头,8000000000001)|8
        /// </summary>
		[Description("拍卖押金")]
        AuctionMoney = 8,

        /// <summary>
        /// 拍卖尾款(订单以"9"打头,9000000000001)|9
        /// </summary>
		[Description("拍卖尾款")]
        AuctionOrder = 9,

        /// <summary>
        /// 电商平台支付（MMall）
        /// </summary>
        [Description("电商平台支付")]
        MMall = 1000,

        /// <summary>
        /// 纯静态页面的分享（青岛万象城）
        /// </summary>
        [Description("纯静态页面的分享")]
        Web = 2000
    }
}
