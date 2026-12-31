package com.jd.mallcoo.tuan.common.enums;

/**
 * 商品参与活动类型
 */
public enum GoodsJoinActivityType implements CommonEnum {
    AllJoined(1, "全部商品参加"),
    SpecifyJoined(2, "指定商品参加");

    private final int code;
    private final String desc;

    GoodsJoinActivityType(int code, String desc) {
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
