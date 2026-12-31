package com.jd.mallcoo.custom.common.enums;

/**
 * 限购业务枚举
 */
public enum PurchaseStatisticsBusinessEnum {
    PESC("PESC", "太古里POC权益兑换限制"),
    VICPRF("VICPRF", "太古里VIC提前预约免费次数限制"),
    VICTRF("VICTRF", "太古里VIC临时预约免费次数限制"),
    VICTF("VICTF", "太古里VIC预约免费下午茶次数限制");

    private final String code;
    private final String desc;

    PurchaseStatisticsBusinessEnum(String code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public String getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }
}
