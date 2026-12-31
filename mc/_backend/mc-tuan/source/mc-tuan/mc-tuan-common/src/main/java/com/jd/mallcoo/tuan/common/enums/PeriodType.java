package com.jd.mallcoo.tuan.common.enums;

/**
 * 有效期类型
 */
public enum PeriodType implements CommonEnum {
    /**
     * 限定有效期
     */
    LimitedValidity(1, "限定有效期"),
    /**
     * 长期有效
     */
    LongTerm(2, "长期有效");

    private final int code;
    private final String desc;

    PeriodType(int code, String desc) {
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
