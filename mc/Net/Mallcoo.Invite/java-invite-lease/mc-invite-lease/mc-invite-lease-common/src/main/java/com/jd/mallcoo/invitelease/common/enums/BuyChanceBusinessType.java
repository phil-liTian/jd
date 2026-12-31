package com.jd.mallcoo.invitelease.common.enums;

/**
 * 购买机会业务类型枚举
 */
public enum BuyChanceBusinessType {
    /**
     * IMS智能营销
     */
    IMS(1, "IMS智能营销"),
    
    /**
     * 京东免费
     */
    JDFree(2, "京东免费");

    private final int code;
    private final String description;

    BuyChanceBusinessType(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }
}