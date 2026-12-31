package com.jd.mallcoo.tuan.common.enums;

/**
 * 周期性限购类型
 */
public enum BuyLimitType implements CommonEnum {
    None(0, "空"),
    Day(1, "每日"),
    Week(2, "每周"),
    Month(3, "每月"),
    General(4, "总限购"),
    SingleBuyLimit(5, "单次限购");

    private final int code;
    private final String desc;

    BuyLimitType(int code, String desc) {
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
