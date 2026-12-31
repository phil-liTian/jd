using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 模块
    /// </summary>
    public enum ModuleType
    {
        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop=1,
        /// <summary>
        /// 商户详情
        /// </summary>
        [Description("商户详情")]
        ShopDetail=11,
        /// <summary>
        /// 商户列表
        /// </summary>
        [Description("商户列表")]
        ShopList = 12,

        /// <summary>
        /// 停车场
        /// </summary>
        [Description("停车场")]
        Park = 2,
        /// <summary>
        /// 停车场 缴费结果
        /// </summary>
        [Description("缴费结果")]
        ParkPayment = 21,
        /// <summary>
        /// 停车场首页
        /// </summary>
        [Description("停车场首页")]
        ParkHome = 22,
        /// <summary>
        /// 订单结果页
        /// </summary>
        [Description("订单结果页")]
        ParkPaymentV3 = 23,
        ///// <summary>
        ///// 停车场首页V3
        ///// </summary>
        //[Description("停车场首页V3")]
        //ParkHomeV3 = 24,

        /// <summary>
        /// 团购
        /// </summary>
        [Description("团购")]
        Tuan = 3,
        /// <summary>
        /// 团购分类
        /// </summary>
        [Description("团购分类")]
        TuanCategory = 31,

        /// <summary>
        /// 团购支付结果
        /// </summary>
        [Description("团购支付结果")]
        TuanPayResult = 32,

        /// <summary>
        /// 猫管家
        /// </summary>
        [Description("猫管家")]
        MG = 4,
        /// <summary>
        /// 扫码领券结果
        /// </summary>
        [Description("扫码领券结果")]
        MGScanQRReceiveCoupons = 41,

        /// <summary>
        /// 餐饮
        /// </summary>
        [Description("餐饮")]
        Restaurant = 5,
        /// <summary>
        /// 排号查询结果
        /// </summary>
        [Description("排号查询结果")]
        RestaurantQueueResult = 51,

        /// <summary>
        /// 积分
        /// </summary>
        [Description("积分")]
        Bonus = 6,
        /// <summary>
        /// 扫码积分成功页
        /// </summary>
        [Description("扫码积分成功页")]
        QrCodeBonusSucc = 61,
        /// <summary>
        /// 拍照积分成功页
        /// </summary>
        [Description("拍照积分成功页")]
        PCodeBonusSucc = 62,
        /// <summary>
        /// 优惠
        /// </summary>
        [Description("优惠")]
        Promotion = 7,
        /// <summary>
        /// 优惠列表
        /// </summary>
        [Description("优惠列表")]
        PromotionList = 71,
        /// <summary>
        /// 积分换礼
        /// </summary>
        [Description("积分换礼")]
        BonusExchangeGift = 8,
        /// <summary>
        /// 积分换礼列表
        /// </summary>
        [Description("积分换礼列表")]
        BonusExchangeGiftList = 81,
        /// <summary>
        /// 直播间
        /// </summary>
        [Description("直播间")]
        DirectSeedingRoom = 9,
        /// <summary>
        /// 直播间列表
        /// </summary>
        [Description("直播间列表")]
        DirectSeedingRoomList = 91,
        /// <summary>
        /// 物品租借
        /// </summary>
        [Description("物品租借")]
        RentalOfGoods = 10,
        /// <summary>
        /// 租借支付结果
        /// </summary>
        [Description("租借支付结果")]
        RentalPayResult = 101,
        /// <summary>
        /// 签到
        /// </summary>
        [Description("签到")]
        SignIn = 110,
        /// <summary>
        /// 租借支付结果
        /// </summary>
        [Description("签到首页")]
        SignIndex = 1101,
    }
}
