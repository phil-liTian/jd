package com.jd.mallcoo.tuan.common.enums;

/**
 * 支付应用
 */
public enum PayApp implements CommonEnum {
    Tuan(1, "团购"),
    Tuan_preprd(2, "团购预发布");

    private final int code;
    private final String desc;

    PayApp(int code, String desc) {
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
