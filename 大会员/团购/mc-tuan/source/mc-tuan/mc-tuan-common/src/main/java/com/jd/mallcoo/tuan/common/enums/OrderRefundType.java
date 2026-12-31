package com.jd.mallcoo.tuan.common.enums;

/**
 * 退款类型
 */
public enum OrderRefundType implements CommonEnum {
    User(0, "用户退款"),
    System(1, "系统退款");

    private final int code;
    private final String desc;

    OrderRefundType(int code, String desc) {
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
