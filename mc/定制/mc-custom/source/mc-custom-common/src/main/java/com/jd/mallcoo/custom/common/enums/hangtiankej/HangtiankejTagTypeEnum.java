package com.jd.mallcoo.custom.common.enums.hangtiankej;

/**
 * 标签类型枚举
 * @author JoyCode
 * @date 2025-03-06
 */
public enum HangtiankejTagTypeEnum {

    /**
     * 写字楼标签
     */
    OFFICE("写字楼会员"),

    /**
     * 酒店标签
     */
    HOTEL("酒店公寓会员");

    private final String value;

    HangtiankejTagTypeEnum(String value) {
        this.value = value;
    }

    public String getValue() {
        return value;
    }
}