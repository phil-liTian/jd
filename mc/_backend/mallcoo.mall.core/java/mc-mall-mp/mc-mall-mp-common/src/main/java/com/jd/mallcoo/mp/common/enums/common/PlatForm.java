package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 开放平台
 *
 * @author mallcoo
 */
public enum PlatForm implements CommonEnum {
    /**
     * 无
     */
    None(0, "无"),
    /**
     * 微信开放平台
     */
    WeiXin(1, "微信开放平台"),
    /**
     * 阿里开放平台
     */
    Ali(2, "阿里开放平台"),
    /**
     * 微信开放平台小程序
     */
    WeiXinMini(11, "微信开放平台小程序"),
    /**
     * 支付宝小程序
     */
    AliPayMini(12, "支付宝小程序"),
    /**
     * 云闪付小程序
     */
    YunShanFuMini(13, "云闪付小程序"),
    /**
     * 抖音小程序
     */
    TiktokMini(14, "抖音小程序");

    private final int code;
    private final String desc;

    PlatForm(int code, String desc) {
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

    /**
     * 根据code获取枚举
     *
     * @param code 代码
     * @return 枚举
     */
    public static PlatForm fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (PlatForm platform : PlatForm.values()) {
            if (platform.getCode() == code) {
                return platform;
            }
        }
        return null;
    }
}
