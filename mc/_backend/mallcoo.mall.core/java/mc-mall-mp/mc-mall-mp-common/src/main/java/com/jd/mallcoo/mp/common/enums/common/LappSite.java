package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 站点类型
 *
 * @author mallcoo
 */
public enum LappSite implements CommonEnum {
    /**
     * 未知
     */
    UNKNOWN(0, "未知"),
    /**
     * 微信公众号
     */
    WECHAT_PUBLIC(1, "微信公众号"),
    /**
     * 支付宝服务窗
     */
    ALIPAY_SERVICE(2, "支付宝服务窗"),
    /**
     * 微信小程序
     */
    WECHAT_MINI(3, "微信小程序"),
    /**
     * 支付宝小程序
     */
    ALIPAY_MINI(4, "支付宝小程序");

    private final int code;
    private final String desc;

    LappSite(int code, String desc) {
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
