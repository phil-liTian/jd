package com.jd.mallcoo.tuan.common.enums;

public enum CouponFilterStatus implements CommonEnum {
    None(0, ""),
    Normal(1, ""),
    Used(2, ""),
    Refunded(3, "");

    private final int code;
    private final String desc;

    CouponFilterStatus(int code, String desc) {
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
