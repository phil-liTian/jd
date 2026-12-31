package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购
 */
public enum TuanType implements CommonEnum {
    /**
     * 团购
     */
    Common(1, "团购"),
    /**
     * 拼团
     */
    Group(2, "拼团"),
    /**
     * 秒杀
     */
    Flash(3, "秒杀");

    private final int code;
    private final String desc;

    TuanType(int code, String desc) {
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
