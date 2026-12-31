package com.jd.mallcoo.custom.common.enums;

/**
 * 订单状态
 */
public enum OrderStatusEnum implements CommonEnum{

    /**
     * 已过期
     */
    EXPIRED(1, "已过期"),
    /**
     * 待生效
     */
    FOR_EFFECT(1, "待生效"),
    /**
     * 生效中
     */
    EFFECT(2, "生效中");

    private final int code;
    private final String desc;

    OrderStatusEnum(int code, String desc) {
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
