package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 使用码类别枚举
 */
public enum UseVCodeType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 平台自己的码|1
     */
    PlatformVCode(1, "平台码"),

    /**
     * 券中心生成的唯一码|2
     */
    CenterVCode(2, "券中心码");

    private final int code;
    private final String desc;

    UseVCodeType(int code, String desc) {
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
