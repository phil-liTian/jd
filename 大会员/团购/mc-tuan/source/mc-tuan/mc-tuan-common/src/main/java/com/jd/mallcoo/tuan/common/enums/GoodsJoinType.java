package com.jd.mallcoo.tuan.common.enums;

/**
 * 活动参与类型
 */
public enum GoodsJoinType implements CommonEnum {
    /**
     * 空
     */
    None(0, "空"),
    /**
     * 指定商品参加
     */
    SpecifyJoined(1, "指定商品参加"),
    /**
     * 全部商品参加
     */
    AllJoined(2, "全部商品参加");

    private final int code;
    private final String desc;

    GoodsJoinType(int code, String desc) {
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
