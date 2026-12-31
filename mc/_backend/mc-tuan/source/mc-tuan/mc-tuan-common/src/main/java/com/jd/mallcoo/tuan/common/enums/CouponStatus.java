package com.jd.mallcoo.tuan.common.enums;

/**
 * 卡券状态
 */
public enum CouponStatus implements CommonEnum {
    Normal(0, "正常"),
    Unknow(2, "未知");

    private final int code;
    private final String desc;

    CouponStatus(int code, String desc) {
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
