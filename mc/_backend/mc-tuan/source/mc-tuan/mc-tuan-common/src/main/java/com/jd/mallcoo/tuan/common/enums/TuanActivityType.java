package com.jd.mallcoo.tuan.common.enums;

/**
 * 团购活动分类
 */
public enum TuanActivityType implements CommonEnum {
    None(0, "空"),
    GlobalLimitBuy(1, "全局限量购买"),
    Cycle(2, "循环开团");

    private final int code;
    private final String desc;

    TuanActivityType(int code, String desc) {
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
