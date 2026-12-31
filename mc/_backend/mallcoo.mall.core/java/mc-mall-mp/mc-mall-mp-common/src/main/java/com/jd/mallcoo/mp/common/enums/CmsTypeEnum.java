package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 系统功能内容类型枚举
 * 目前仅系统功能或自定义链接
 *
 * @author mallcoo
 */
public enum CmsTypeEnum implements CommonEnum {
    /**
     * 系统功能
     */
    SYSFUNC(1, "系统功能"),
    /**
     * 自定义链接
     */
    CUSTOM_URL(2, "自定义链接"),
    /**
     * 小程序跳转
     */
    MINIPROGRAM(3, "小程序跳转"),
    /**
     * 小程序插件
     */
    PLUGIN_UNIT(4, "小程序插件"),
    /**
     * 自定义链接（新）
     */
    NEW_CUSTOM_URL(6, "自定义链接（新）");

    private final int code;
    private final String desc;

    CmsTypeEnum(int code, String desc) {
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
