package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券所属层级
 */
public enum LevelType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 商场券|1
     */
    Mall(1, "商场券"),

    /**
     * 集团券|2
     */
    Group(2, "集团券"),

    /**
     * 商户券|3
     */
    Shop(3, "商户券");

    private final int code;
    private final String desc;

    LevelType(int code, String desc) {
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
