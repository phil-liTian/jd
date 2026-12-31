package com.jd.mallcoo.custom.common.enums.hangtiankej;

/**
 * 标签来源枚举
 * @author JoyCode
 * @date 2025-03-06
 */
public enum HangtiankejTagSourceEnum {

    /**
     * 写字楼认证来源
     */
    OFFICE_CERT("office_cert"),

    /**
     * 酒店认证来源
     */
    HOTEL_CERT("hotel_cert");

    private final String value;

    HangtiankejTagSourceEnum(String value) {
        this.value = value;
    }

    public String getValue() {
        return value;
    }
}