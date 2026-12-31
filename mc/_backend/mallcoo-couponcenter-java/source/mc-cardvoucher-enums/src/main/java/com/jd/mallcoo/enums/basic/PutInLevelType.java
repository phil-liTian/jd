package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券投放主体类型
 */
public enum PutInLevelType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 商场|1
     */
    Mall(1, "商场"),

    /**
     * 集团|2
     */
    Group(2, "集团"),

    /**
     * 商家|3
     */
    Shop(3, "商家");

    private final int code;
    private final String desc;

    PutInLevelType(int code, String desc) {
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
