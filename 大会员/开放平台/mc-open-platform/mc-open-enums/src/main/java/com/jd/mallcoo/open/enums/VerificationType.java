package com.jd.mallcoo.open.enums;

/**
 * 核销类型
 */
public enum VerificationType implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    NONE(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 不用核销
     */
    NOT_VERIFICATION(1, "不用核销"),

    /**
     * 商场核销
     */
    MALL_VERIFICATION(2, "商场核销"),

    /**
     * 商家核销
     */
    SHOP_VERIFICATION(3, "商家核销");

    private final int code;
    private final String desc;

    VerificationType(int code, String desc) {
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
