package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author liuxiaoqing45
 * @date 2025/10/16
 */
public enum SettingType  implements CommonEnum {
    /**
     * 项目
     */
    PROJECT(0,"项目"),
    /**
     * 集团
     */
    GROUP(1,"集团");
    private final int code;
    private final String desc;

    SettingType(int code, String desc) {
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

