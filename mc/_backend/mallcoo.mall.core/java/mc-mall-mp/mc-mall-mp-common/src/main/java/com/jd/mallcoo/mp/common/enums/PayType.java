package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 支付类型
 */
public enum PayType implements CommonEnum {
    
    NoSelect(0, "未选择"),
    Cash(1, "现金"),
    AliPay(2, "支付宝"),
    EBank(3, "网银"),
    Mobile(4, "手机支付"),
    UnionPay(5, "银联"),
    CinemaCard(6, "影院会员卡支付"),
    TenPay(7, "财付通"),
    MpPay(8, "微信公众平台支付"),
    WeixinPay(9, "微信开放平台支付"),
    AliPayWap(10, "支付宝wap"),
    UnionPayControl(11, "银联控件"),
    BaiDuWapPay(12, "百度Wap支付"),
    UnionPayAllWay(13, "银联全渠道"),
    PaPay(18, "平安付支付"),
    UmsWxPay(19, "银联商务"),
    AliNoSec(20, "支付宝免密"),
    AliJsPay(21, "支付宝服务窗支付"),
    WftWx(22, "威富通微信支付"),
    WxNoSec(23, "微信免密支付"),
    WxMin(25, "微信小程序支付"),
    CmbPay(26, "招行一网通"),
    CmbNoSecPay(29, "招行无感停车"),
    UmsMinPay(30, "银联商务微信小程序支付"),
    CmbQRPay(31, "招商银行二维码支付"),
    JdPay(32, "京东白条"),
    WxPayNew(33, "微信电商收付通"),
    JdNoSecPay(34, "白条无感支付"),
    CCBWxMinPay(35, "建行微信小程序支付"),
    AllInWxPay(36, "通联支付"),
    JdaWhiteBill(38, "白条分期"),
    QmfMinPay(39, "全民付小程序支付"),
    JdaWxPay(42, "聚合微信支付"),
    JdaAliPay(43, "聚合支付宝支付"),
    WxBusinessCirclePay(47, "微信商圈收付通"),
    JsbWxPay(48, "江苏银行微信支付"),
    WxPointNoSec(49, "微信支付分免密支付"),
    AliMinPay(50, "支付宝小程序支付"),
    InJoyWxMinPay(51, "卓悦汇微信小程序支付"),
    YunShanFuMinPay(52, "云闪付小程序支付"),
    QmfWxPay(53, "全民付微信公众号支付"),
    Huajifen(54, "花积分支付"),
    ICBCWxMin(55, "工行微信小程序支付"),
    Injoyminwallet(57, "卓悦汇小程序钱包支付"),
    Lakalawxmin(58, "拉卡拉微信小程序支付"),
    JNIParkWxMinPay(59, "江南爱停车微信小程序支付"),
    BestPay(60, "翼支付"),
    XinHeValueCard(63, "星河提货卡"),
    TiktokPay(66, "抖音支付"),
    MemberPoint(99, "非现金支付"),
    HandOperate(100, "手动发送"),
    MemberPointFst(101, "积分优先"),
    PreCardFst(102, "储值卡优先"),
    CouponPay(104, "停车券抵扣"),
    AliAppPay(88, "支付宝App支付"),
    AliWapPay(89, "支付宝收银台支付"),
    OfflineRemit(999, "线下打款");
    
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
