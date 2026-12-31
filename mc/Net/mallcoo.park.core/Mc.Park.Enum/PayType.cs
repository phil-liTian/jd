using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 支付类型(现金|1,支付宝|2,网银|3,手机支付|4,银联|5,影院会员卡支付|6,财付通|7)
    /// </summary>
    public enum PayType
    {
        /// <summary>
        /// 现金|1
        /// </summary>
        [Description("现金")]
        Cash = 1,

        /// <summary>
        /// 网银|3
        /// </summary>
        [Description("网银")]
        EBank = 3,

        /// <summary>
        /// 手机支付|4
        /// </summary>
        [Description("手机支付")]
        Mobile = 4,

        /// <summary>
        /// 影院会员卡支付|6
        /// </summary>
        [Description("影院会员卡支付")]
        CinemaCard = 6,

        /// <summary>
        /// 财付通|7
        /// </summary>
        [Description("财付通")]
        TenPay = 7,


        /**********以下是在使用的类型**************/

        /// <summary>
        /// 未选择
        /// </summary>
        [Description("未选择")]
        NoSelect = 0,

        /// <summary>
        /// 支付宝|2
        /// </summary>
        [Description("支付宝")]
        AliPay = 2,

        /// <summary>
        /// 银联插件，逐步淘汰，使用银联控件|5
        /// </summary>
        [Description("银联")]
        UnionPay = 5,

        /// <summary>
        /// 微信公众平台支付|8
        /// </summary>
        [Description("微信公众平台支付")]
        MpPay = 8,

        /// <summary>
        /// 微信开放平台支付|9
        /// </summary>
        [Description("微信开放平台支付")]
        WeixinPay = 9,

        /// <summary>
        /// 支付宝Wap|10
        /// </summary>
        [Description("支付宝wap")]
        AliPayWap = 10,

        /// <summary>
        /// 银联控件|11
        /// </summary>
        [Description("银联控件")]
        UnionPayControl = 11,

        /// <summary>
        /// 百度Wap支付|12
        /// </summary>
        [Description("百度Wap支付")]
        BaiDuWapPay = 12,

        /// <summary>
        /// 银联全渠道|13
        /// </summary>
        [Description("银联全渠道")]
        UnionPayAllWay = 13,

        /// <summary>
        /// 非现金支付|99
        /// </summary>
        [Description("非现金支付")]
        MemberPoint = 99,

        /// <summary>
        /// 手动发送|100
        /// </summary>
        [Description("手动发送")]
        HandOperate = 100,

        /// <summary>
        /// 停车券抵扣|104
        /// </summary>
        [Description("停车券抵扣")]
        CouponPay = 104,

        #region 支付中心用支付宝新接口
        /// <summary>
        /// 支付宝移动支付
        /// </summary>
        [Description("支付宝App支付")]
        AliAppPay = 88,
        /// <summary>
        /// 支付宝Wap支付
        /// </summary>
        [Description("支付宝收银台支付")]
        AliWapPay = 89,
        /// <summary>
        /// 平安付支付
        /// </summary>
        [Description("平安付支付")]
        PaPay = 18,
        /// <summary>
        /// 银联商务
        /// </summary>
        [Description("银联商务")]
        UmsWxPay = 19,
        /// <summary>
        /// 支付宝免密
        /// </summary>
        [Description("支付宝免密")]
        AliNoSec = 20,
        /// <summary>
        /// 支付宝服务窗支付
        /// </summary>
        [Description("支付宝服务窗支付")]
        AliJsPay = 21,
        /// <summary>
        /// 威富通微信支付
        /// </summary>
        [Description("威富通微信支付")]
        WftWx = 22,
        /// <summary>
        /// 微信免密支付
        /// </summary>
        [Description("微信免密支付")]
        WxNoSec = 23,
        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("微信小程序支付")]
        WxMin = 25,
        /// <summary>
        /// 招行一网通
        /// </summary>
        [Description("招行一网通")]
        CmbPay = 26,
        /// <summary>
        /// 招行无感停车
        /// </summary>
        [Description("招行无感停车")]
        CmbNoSecPay = 29,
        /// <summary>
        /// 银联商务微信小程序支付
        /// </summary>
        [Description("银联商务微信小程序支付")]
        UmsMinPay = 30,
        /// <summary>
        /// 招商银行二维码支付
        /// </summary>
        [Description("招商银行二维码支付")]
        CmbQRPay = 31,

        /// <summary>
        /// 京东白条
        /// </summary>
        [Description("京东白条")]
        JdPay = 32,

        /// <summary>
        /// 微信电商收付通
        /// </summary>
        [Description("微信电商收付通")]
        WxPayNew = 33,

        /// <summary>
        /// 白条无感支付
        /// </summary>
        [Description("白条无感支付")]
        JdNoSecPay = 34,

        /// <summary>
        /// 建行微信小程序
        /// </summary>
        [Description("建行微信小程序支付")]
        CCBWxMinPay = 35,

        /// <summary>
        /// 通联支付
        /// </summary>
        [Description("通联支付")]
        AllInWxPay = 36,

        /// <summary>
        /// 聚合白条支付
        /// </summary>
        [Description("白条分期")]
        JdaWhiteBill = 38,

        /// <summary>
        /// 银联商务全民付微信小程序支付
        /// </summary>
        [Description("全民付小程序支付")]
        QmfMinPay = 39,

        /// <summary>
        /// 京东聚合微信支付
        /// </summary>
        [Description("聚合微信支付")]
        JdaWxPay = 42,

        /// <summary>
        /// 京东聚合支付宝支付
        /// </summary>
        [Description("聚合支付宝支付")]
        JdaAliPay = 43,
        /// <summary>
        ///微信商圈收付通
        /// </summary>
        [Description("微信商圈收付通")]
        WxBusinessCirclePay = 47,
        /// <summary>
        /// 江苏银行微信支付
        /// </summary>
        [Description("江苏银行微信支付")]
        JsbWxPay = 48,
        /// <summary>
        /// 微信支付分免密支付
        /// </summary>
        [Description("微信支付分免密支付")]
        WxPointNoSec = 49,
        /// <summary>
        /// 支付宝小程序支付
        /// </summary>
        [Description("支付宝小程序支付")]
        AliMinPay = 50,
        /// <summary>
        /// 卓悦汇微信小程序支付
        /// </summary>
        [Description("卓悦汇微信小程序支付")]
        InJoyWxMinPay = 51,
        /// <summary>
        /// 云闪付小程序支付
        /// </summary>
        [Description("云闪付小程序支付")]
        YunShanFuMinPay = 52,
        /// <summary>
        /// 全民付微信公众号支付
        /// </summary>
        [Description("全民付微信公众号支付")]
        QmfWxPay = 53,
        /// <summary>
        /// 花积分支付
        /// </summary>
        [Description("花积分支付")]
        Huajifen = 54,
        /// <summary>
        /// 工行微信小程序支付
        /// </summary>
        [Description("工行微信小程序支付")]
        ICBCWxMin = 55,
        /// <summary>
        /// 卓悦汇小程序钱包支付
        /// </summary>
        [Description("卓悦汇小程序钱包支付")]
        Injoyminwallet = 57,
        /// <summary>
        /// 拉卡拉微信小程序支付
        /// </summary>
        [Description("拉卡拉微信小程序支付")]
        Lakalawxmin = 58,
        /// <summary>
        /// 江南爱停车微信小程序支付
        /// </summary>
        [Description("江南爱停车微信小程序支付")]
        JNIParkWxMinPay = 59,
        /// <summary>
        /// 翼支付
        /// </summary>
        [Description("翼支付")]
        BestPay = 60,

        /// <summary>
        /// 云谷微信小程序支付
        /// </summary>
        [Description("云谷微信小程序支付")]
        YunGuWxMinPay = 64,

        /// <summary>
        /// 云谷支付宝小程序支付
        /// </summary>
        [Description("云谷支付宝小程序支付")]
        YunGuAliMinPay = 65,

        /// <summary>
        /// 通联微信小程序支付
        /// </summary>
        [Description("通联微信小程序支付")]
        AllInWxMin = 67,

        /// <summary>
        /// 江苏银行微信小程序支付
        /// </summary>
        [Description("江苏银行微信小程序支付")]
        JsbWxMinPay = 69,

        #endregion
        #region 南京新城市专用
        /// <summary>
        /// 积分优先|101
        /// </summary>
        [Description("积分优先")]
        MemberPointFst = 101,

        /// <summary>
        /// 储值卡优先|102
        /// </summary>
        [Description("储值卡优先")]
        PreCardFst = 102,
        #endregion

        #region 电商专属

        /// <summary>
        /// 线下打款| 999 (需与支付中心约束)
        /// </summary>
        [Description("线下打款")]
        OfflineRemit = 999,

        #endregion

        /// <summary>
        /// 客服台缴费|1001
        /// </summary>
        [Description("客服台缴费")]
        CustomerPayment = 1001,

    }
}
