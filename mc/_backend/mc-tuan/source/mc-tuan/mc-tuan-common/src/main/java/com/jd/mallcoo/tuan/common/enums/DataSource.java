package com.jd.mallcoo.tuan.common.enums;

/**
 * 数据来源
 */
public enum DataSource implements CommonEnum {
    /**
     * 安卓|1
     */
    Android(1, "安卓"),

    /**
     * 苹果|2
     */
    IOS(2, "苹果"),

    /**
     * 网站|3
     */
    Web(3, "网站"),

    /**
     * 商家设备
     */
    ShopDevice(4, "商家设备"),

    /**
     * 微信接口
     */
    Weixin(5, "微信接口"),

    /**
     * Portal
     */
    Portal(6, "Portal"),

    /**
     * 支付宝App
     */
    AliPay(7, "支付宝App"),

    /**
     * 车场成万定制
     */
    Park_ChenWan(8, "车场成万定制"),

    /**
     * 平安付
     */
    PinganFU(9, "平安付"),

    /**
     * 新美大
     */
    MeiTuan(10, "新美大"),

    /**
     * 微信小程序
     */
    MiniWeixin(11, "微信小程序"),

    /**
     * 微信会员卡
     */
    WeixinCard(12, "微信会员卡"),

    /**
     * 美味
     */
    Meiwei(13, "美味"),

    /**
     * 及刻快应用
     */
    JiKeKuaiYingYong(14, "及刻快应用"),

    /**
     * 淘宝
     */
    Taobao(15, "淘宝"),

    /**
     * 招商银行
     */
    CMB(16, "招商银行"),

    /**
     * 管理后台
     */
    ManagementBackstage(17, "管理后台"),

    /**
     * Pos
     */
    Pos(18, "Pos"),

    /**
     * 智慧大屏
     */
    Screen(19, "智慧大屏"),

    /**
     * 智慧大屏至移动端
     */
    ScreenToMobile(20, "智慧大屏至移动端"),

    /**
     * 支付宝小程序
     */
    MiniAliPay(21, "支付宝小程序"),

    /**
     * 云闪付
     */
    Yunshanfu(22, "云闪付");

    private final int code;
    private final String desc;

    DataSource(int code, String desc) {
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