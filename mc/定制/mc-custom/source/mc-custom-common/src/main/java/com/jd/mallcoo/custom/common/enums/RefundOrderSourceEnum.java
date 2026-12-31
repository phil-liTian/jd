package com.jd.mallcoo.custom.common.enums;

/**
 * 退款单
 */
public enum RefundOrderSourceEnum implements CommonEnum{

    /**
     * 荟聚服务 - 物品领取、礼品包装
     */
    RECEIVE_SERVICE(1, "荟聚服务");

    private final int code;
    private final String desc;

    RefundOrderSourceEnum(int code, String desc) {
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
