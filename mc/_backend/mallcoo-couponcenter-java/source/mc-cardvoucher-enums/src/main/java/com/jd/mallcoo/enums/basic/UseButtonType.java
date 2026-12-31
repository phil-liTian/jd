package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券使用按钮动作类型
 */
public enum UseButtonType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错|0
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 自定义Url|1
     */
    CustomUrl(1, "自定义Url");

    private final int code;
    private final String desc;

    UseButtonType(int code, String desc) {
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
