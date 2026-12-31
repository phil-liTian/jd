package com.jd.mallcoo.tuan.common.enums;

/**
 * 活动商品限购类型
 */
public enum GoodsLimitType implements CommonEnum {
    None(0, "空"),
    GoodsKind(1, "按商品种类"),
    BuyChance(2, "按购买机会");

    private final int code;
    private final String desc;

    GoodsLimitType(int code, String desc) {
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
