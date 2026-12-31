package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券变更平台
 */
public enum CouponChangePlatformV2 implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * Web端|2
     */
    Web(2, "Web端"),

    /**
     * 微信|3
     */
    WiXin(3, "微信"),

    /**
     * IOS APP|4
     */
    IOS(4, "IOS APP"),

    /**
     * Android APP|5
     */
    Android(5, "Android APP"),

    /**
     * 桌面程序|6
     */
    WinFrom(6, "桌面程序"),

    /**
     * 其它|7
     */
    Other(7, "其它"),

    /**
     * 支付宝|8
     */
    AliPay(8, "支付宝"),

    /**
     * 微信小程序|9
     */
    MiniWeixin(9, "微信小程序"),

    /**
     * 微信券系统|10
     */
    WechatVoucherSystem(10, "微信券系统"),

    /**
     * 云闪付券系统|11
     */
    YunShanFuCouponSystem(11, "云闪付券系统");

    private final int code;
    private final String desc;

    CouponChangePlatformV2(int code, String desc) {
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
