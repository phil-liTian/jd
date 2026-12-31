package com.jd.mallcoo.tuan.common.enums;

/**
 * 券核销类型
 */
public enum CouponVerificationType implements CommonEnum {
    None(0, ""),
    MallVerification(1, "商场核销"),
    ShopVerification(2, "商家核销");

    private final int code;
    private final String desc;

    CouponVerificationType(int code, String desc) {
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
