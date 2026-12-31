package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 系统功能内容类型
 */
public enum CmsType implements CommonEnum {
    Sysfunc(1, "系统功能"),
    CustomUrl(2, "自定义链接"),
    Miniprogram(3, "小程序跳转"),
    PluginUnit(4, "小程序插件"),
    NewCustomUrl(6, "自定义链接（新）");

    private final int code;
    private final String desc;

    CmsType(int code, String desc) {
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