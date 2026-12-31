package com.jd.mallcoo.custom.common.enums.mall;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 支付类型
 */
public enum PayType implements CommonEnum {
    /**
     * 现金|1
     */
    Cash(1, "现金"),

    /**
     * 网银|3
     */
    EBank(3, "网银"),

    /**
     * 手机支付|4
     */
    Mobile(4, "手机支付"),

    /**
     * 影院会员卡支付|6
     */
    CinemaCard(6, "影院会员卡支付"),

    /**
     * 财付通|7
     */
    TenPay(7, "财付通"),

    /**
     * 未选择
     */
    NoSelect(0, ""),

    /**
     * 支付宝|2
     */
    AliPay(2, "支付宝"),

    /**
     * 银联插件，逐步淘汰，使用银联控件|5
     */
    UnionPay(5, "银联"),

    /**
     * 微信公众平台支付|8
     */
    MpPay(8, "微信公众平台支付"),

    /**
     * 微信开放平台支付|9
     */
    WeixinPay(9, "微信开放平台支付"),

    /**
     * 支付宝Wap|10
     */
    AliPayWap(10, "支付宝wap"),

    /**
     * 银联控件|11
     */
    UnionPayControl(11, "银联控件"),

    /**
     * 百度Wap支付|12
     */
    BaiDuWapPay(12, "百度Wap支付"),

    /**
     * 银联全渠道|13
     */
    UnionPayAllWay(13, "银联全渠道"),

    /**
     * 非现金支付|99
     */
    MemberPoint(99, "非现金支付"),

    /**
     * 手动发送|100
     */
    HandOperate(100, "手动发送"),

    /**
     * 停车券抵扣|104
     */
    CouponPay(104, "停车券抵扣"),

    /**
     * 支付宝移动支付
     */
    AliAppPay(88, "支付宝App支付"),

    /**
     * 支付宝Wap支付
     */
    AliWapPay(89, "支付宝收银台支付"),

    /**
     * 平安付支付
     */
    PaPay(18, "平安付支付"),

    /**
     * 银联商务
     */
    UmsWxPay(19, "银联商务"),

    /**
     * 支付宝免密
     */
    AliNoSec(20, "支付宝免密"),

    /**
     * 支付宝服务窗支付
     */
    AliJsPay(21, "支付宝服务窗支付"),

    /**
     * 威富通微信支付
     */
    WftWx(22, "威富通微信支付"),

    /**
     * 微信免密支付
     */
    WxNoSec(23, "微信免密支付"),

    /**
     * 微信小程序
     */
    WxMin(25, "微信小程序支付"),

    /**
     * 招行一网通
     */
    CmbPay(26, "招行一网通"),

    /**
     * 招行无感停车
     */
    CmbNoSecPay(29, "招行无感停车"),

    /**
     * 银联商务微信小程序支付
     */
    UmsMinPay(30, "银联商务微信小程序支付"),

    /**
     * 招商银行二维码支付
     */
    CmbQRPay(31, "招商银行二维码支付"),

    /**
     * 京东白条
     */
    JdPay(32, "京东白条"),

    /**
     * 微信电商收付通
     */
    WxPayNew(33, "微信电商收付通"),

    /**
     * 白条无感支付
     */
    JdNoSecPay(34, "白条无感支付"),

    /**
     * 建行微信小程序
     */
    CCBWxMinPay(35, "建行微信小程序支付"),

    /**
     * 通联支付
     */
    AllInWxPay(36, "通联支付"),

    /**
     * 聚合白条支付
     */
    JdaWhiteBill(38, "白条分期"),

    /**
     * 银联商务全民付微信小程序支付
     */
    QmfMinPay(39, "全民付小程序支付"),

    /**
     * 京东聚合微信支付
     */
    JdaWxPay(42, "聚合微信支付"),

    /**
     * 京东聚合支付宝支付
     */
    JdaAliPay(43, "聚合支付宝支付"),

    /**
     * 微信商圈收付通
     */
    WxBusinessCirclePay(47, "微信商圈收付通"),

    /**
     * 江苏银行微信支付
     */
    JsbWxPay(48, "江苏银行微信支付"),

    /**
     * 微信支付分免密支付
     */
    WxPointNoSec(49, "微信支付分免密支付"),

    /**
     * 支付宝小程序支付
     */
    AliMinPay(50, "支付宝小程序支付"),

    /**
     * 卓悦汇微信小程序支付
     */
    InJoyWxMinPay(51, "卓悦汇微信小程序支付"),

    /**
     * 云闪付小程序支付
     */
    YunShanFuMinPay(52, "云闪付小程序支付"),

    /**
     * 全民付微信公众号支付
     */
    QmfWxPay(53, "全民付微信公众号支付"),

    /**
     * 花积分支付
     */
    Huajifen(54, "花积分支付"),

    /**
     * 工行微信小程序支付
     */
    ICBCWxMin(55, "工行微信小程序支付"),

    /**
     * 卓悦汇小程序钱包支付
     */
    Injoyminwallet(57, "卓悦汇小程序钱包支付"),

    /**
     * 拉卡拉微信小程序支付
     */
    Lakalawxmin(58, "拉卡拉微信小程序支付"),

    /**
     * 江南爱停车微信小程序支付
     */
    JNIParkWxMinPay(59, "江南爱停车微信小程序支付"),

    /**
     * 翼支付
     */
    BestPay(60, "翼支付"),

    /**
     * 抖音支付
     */
    TiktokPay(66, "抖音支付"),

    /**
     * 积分优先|101
     */
    MemberPointFst(101, "积分优先"),

    /**
     * 储值卡优先|102
     */
    PreCardFst(102, "储值卡优先"),

    /**
     * 线下打款| 999 (需与支付中心约束)
     */
    OfflineRemit(999, "线下打款"),

    /**
     * 储值卡 | 63 星河提货卡
     */
    XinHeValueCard(63, "星河提货卡");

    private final int code;
    private final String desc;

    PayType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}

