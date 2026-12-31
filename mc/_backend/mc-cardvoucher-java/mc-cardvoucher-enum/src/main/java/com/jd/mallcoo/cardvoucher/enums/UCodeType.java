package com.jd.mallcoo.cardvoucher.enums;

public enum UCodeType implements CommonEnum{
    CouponSys(21, "卡券系统")
    ;

    private final int code;
    private final String desc;

    UCodeType(int code, String desc) {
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