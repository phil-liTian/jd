package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 自定义链接类型枚举
 *
 * @author mallcoo
 */
public enum CustomUrlTypeEnum implements CommonEnum {
    /**
     * 系统功能
     */
    H5(1, "系统功能"),
    /**
     * 微信小程序
     */
    WE_CHAT_MINI_PROGRAM(2, "微信小程序"),
    /**
     * 微信插件
     */
    WE_CHAT_PLUGIN(3, "微信插件"),
    /**
     * 支付宝小程序
     */
    ALI_PAY_MINI_PROGRAM(4, "支付宝小程序"),
    /**
     * 支付宝插件
     */
    ALI_PAY_PLUGIN(5, "支付宝插件");

    private final int code;
    private final String desc;

    CustomUrlTypeEnum(int code, String desc) {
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
