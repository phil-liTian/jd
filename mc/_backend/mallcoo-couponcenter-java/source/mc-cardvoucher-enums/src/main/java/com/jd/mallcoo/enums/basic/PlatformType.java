package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券平台类别枚举
 */
public enum PlatformType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 猫酷券|1
     */
    Mallcoo(1, "商场券"),

    /**
     * 微信券|3
     */
    Weixin(3, "微信券"),

    /**
     * 武商券|5
     */
    WuShang(5, "武商券"),

    /**
     * 云闪付券|6
     */
    YunShanFu(6, "云闪付券"),

    /**
     * 昂捷券|7
     */
    Enjoyit(7, "昂捷券"),

    /**
     * 科传券|8
     */
    KeChuan(8, "科传券");

    private final int code;
    private final String desc;

    PlatformType(int code, String desc) {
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
