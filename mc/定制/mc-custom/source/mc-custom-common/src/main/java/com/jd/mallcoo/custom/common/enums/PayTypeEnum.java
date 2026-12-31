package com.jd.mallcoo.custom.common.enums;


/**
 * 支付方式
 */
public enum PayTypeEnum implements CommonEnum{
    None(0,"无意义数据"),
    WxMpPay(8,"微信公众号支付"),
    AliWapPay(89,"支付宝收银台支付"),
    WxOpenPay(9,"微信App支付"),
    AliAppPay(88,"支付宝App支付"),
    AliWapPayV1(10,"支付宝收银台支付旧版"),
    AliAppPayV1(2,"支付宝移动支付旧版"),
    UnionPay(13,"银联全渠道支付"),
    PaPay(18,"平安付支付"),
    PaOffLine(99999,"平安付支付"),
    UmsWxPay(19,"银联商务微信"),
    AliNoSec(20,"支付宝免密"),
    AliJsPay(21,"支付宝服务窗支付"),
    WftWx(22,"威富通微信支付"),
    WxNoSec(23,"微信免密支付"),
    UmsAliPay(24,"银联商务支付宝"),
    WxMin(25,"微信小程序支付"),
    CmbPay(26,"招商银行一网通支付"),
    CmbNoSecPay(29,"招行无感停车"),
    UmsMinPay(30,"银联商务微信小程序支付"),
    JdPay(32,"京东白条"),
    WxPayNew(33,"微信电商收付通"),
    WxBusinessPay(100,"微信电商收付通"),
    JdNoSecPay(34,"白条无感支付"),
    CCBWxMinPay(35,"建行微信小程序支付"),
    AllInWxPay(36,"通联支付"),
    CmbQRPay(31,"招商银行二维码支付"),
    JdaWhiteBill(38,"白条分期"),
    QmfMinPay(39,"全民付小程序支付"),
    JdaHeLiQrPay(40,"合利宝码付"),
    JdaHeLiPosPay(41,"合利宝Pos支付"),
    JdaWxPay(42,"聚合微信支付"),
    JdaAliPay(43,"聚合支付宝支付"),
    JdaWxMinPay(44,"聚合微信小程序支付"),
    JdaUmsPay(45,"聚合银联支付"),
    JdAggregate(46,"聚合支付"),
    WxBusinessCirclePay(47,"微信商圈收付通"),
    JsbWxPay(48,"江苏银行微信支付"),
    WxPointNoSec(49,"微信支付分免密支付"),
    AliMinPay(50,"支付宝小程序支付"),
    InJoyWxMinPay(51,"卓悦汇微信小程序支付"),
    YunShanFuMinPay(52,"云闪付小程序支付"),
    QmfWxPay(53,"全民付微信公众号支付");

    private final int code;
    private final String desc;

    PayTypeEnum(int code, String desc) {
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

    public static String getDesc(int code) {
        PayTypeEnum[] prints = PayTypeEnum.values();
        for (PayTypeEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

    public static PayTypeEnum getEnum(int code) {
        PayTypeEnum[] o = PayTypeEnum.values();
        for (PayTypeEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
