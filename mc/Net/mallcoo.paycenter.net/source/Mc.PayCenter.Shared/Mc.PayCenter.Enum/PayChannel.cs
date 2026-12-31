using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Mc.Mall.Enum;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 支付渠道
    /// 此枚举不在维护，最后一个枚举的类型为外部路由渠道类型
    /// </summary>
    public enum PayChannel : int
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// 微信公众号支付
        /// </summary>
        [Description("微信公众号支付")]
        WxMpPay = 8,

        /// <summary>
        /// 支付宝收银台支付
        /// 在普通H5里面使用的支付方式
        /// </summary>
        [Description("支付宝收银台支付")]
        AliWapPay = 89,
        /// <summary>
        /// 微信开放平台支付
        /// </summary>
        [Description("微信App支付")]
        WxOpenPay = 9,
        /// <summary>
        /// 支付宝移动支付
        /// </summary>
        [Description("支付宝App支付")]
        AliAppPay = 88,
        /// <summary>
        /// 支付宝收银台支付旧版
        /// </summary>
        [Description("支付宝收银台支付旧版")]
        AliWapPayV1 = 10,
        /// <summary>
        /// 支付宝移动支付旧版
        /// </summary>
        [Description("支付宝移动支付旧版")]
        AliAppPayV1 = 2,
        /// <summary>
        /// 银联全渠道支付
        /// </summary>
        [Description("银联全渠道支付")]
        UnionPay = 13,
        /// <summary>
        /// 平安付支付
        /// </summary>
        [Description("平安付支付")]
        PaPay = 18,
        /// <summary>
        /// 平安付支付线下交易信息同步专用
        /// </summary>
        [Description("平安付支付")]
        PaOffLine = 99999,
        /// <summary>
        /// 银联商务
        /// </summary>
        [Description("银联商务微信")]
        UmsWxPay = 19,
        /// <summary>
        /// 支付宝免密
        /// </summary>
        [Description("支付宝免密")]
        AliNoSec = 20,

        /// <summary>
        /// 支付宝服务窗支付，
        /// 在支付宝环境中使用的支付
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
        /// 银联商务
        /// </summary>
        [Description("银联商务支付宝")]
        UmsAliPay = 24,
        /// <summary>
        /// 微信小程序
        /// </summary>
        [Description("微信小程序支付")]
        WxMin = 25,

        /// <summary>
        /// 招商银行一网通支付
        /// </summary>
        [Description("招商银行一网通支付")]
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
        /// 京东支付
        /// </summary>
        [Description("京东白条")]
        JdPay = 32,

        /// <summary>
        /// 微信电商收付通
        /// </summary>
        [Description("微信电商收付通")]
        WxPayNew = 33,

        /// 微信电商收付通
        /// </summary>
        [Description("微信电商收付通")]
        WxBusinessPay = 100,

        /// <summary>
        /// 白条无感支付（京东无感支付）
        /// </summary>
        [Description("白条无感支付")]
        JdNoSecPay = 34,

        /// <summary>
        /// 建行微信小程序支付
        /// </summary>
        [Description("建行微信小程序支付")]
        CCBWxMinPay = 35,

        /// <summary>
        /// 通联支付
        /// </summary>
        [Description("通联支付")]
        AllInWxPay = 36,

        /// <summary>
        /// 招商银行二维码支付
        /// </summary>
        [Description("招商银行二维码支付")]
        CmbQRPay = 31,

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
        /// 合利宝码付
        /// </summary>
        [Description("合利宝码付")]
        JdaHeLiQrPay = 40,
        /// <summary>
        /// 合利宝Pos支付
        /// </summary>
        [Description("合利宝Pos支付")]
        JdaHeLiPosPay = 41,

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
        /// 京东聚合微信小程序支付
        /// </summary>
        [Description("聚合微信小程序支付")]
        JdaWxMinPay = 44,
        /// <summary>
        /// 聚合银联支付
        /// </summary>
        [Description("聚合银联支付")]
        JdaUmsPay = 45,

        /// <summary>
        /// 京东聚合支付
        /// </summary>
        [Description("聚合支付")]
        JdAggregate = 46,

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


        [Description("通联支付分账")]
        AllInSharing =70,

        /// <summary>
        /// 通用渠道类型
        /// </summary>
        [Description("通用渠道类型")]
        CommonPay = 999
    }
    /// <summary>
    /// 支付渠道扩展信息
    /// </summary>
    public class ChannelExtend
    {
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 是否公共（有部分只能某些商场使用）
        /// </summary>
        public bool IsPublic { get; set; }
        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; }
        /// <summary>
        /// 英文名称
        /// </summary>
        public string EnName { get; set; }
        /// <summary>
        /// 详细名称
        /// </summary>
        public string DetailName { get; set; }

        /// <summary>
        /// 是否支持合单支付，如果支持合单支付，相关的service取值可能存在差异
        /// </summary>
        public bool IsSupportCombine { get; set; }
    }
}
