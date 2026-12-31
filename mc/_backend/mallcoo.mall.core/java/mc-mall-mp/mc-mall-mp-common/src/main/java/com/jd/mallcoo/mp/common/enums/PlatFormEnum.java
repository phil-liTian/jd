package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 开放平台枚举
 *
 * @author mallcoo
 */
public enum PlatFormEnum implements CommonEnum {
    /**
     * 自定义时不需要选择平台
     */
    NONE(0, "自定义时不需要选择平台"),
    /**
     * 微信开放平台
     */
    WEI_XIN(1, "微信开放平台"),
    /**
     * 阿里开放平台
     */
    ALI(2, "阿里开放平台"),
    /**
     * 微信开放平台小程序
     */
    WEIXIN_MINI(11, "微信开放平台小程序"),
    /**
     * 支付宝小程序
     */
    ALI_PAY_MINI(12, "支付宝小程序"),
    /**
     * 云闪付小程序
     */
    YUN_SHAN_FU_MINI(13, "云闪付小程序"),
    /**
     * 抖音小程序
     */
    TIKTOK_MINI(14, "抖音小程序");

    private final int code;
    private final String desc;

    PlatFormEnum(int code, String desc) {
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
