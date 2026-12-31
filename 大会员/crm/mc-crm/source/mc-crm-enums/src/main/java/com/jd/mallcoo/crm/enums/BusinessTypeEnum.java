package com.jd.mallcoo.crm.enums;

public enum  BusinessTypeEnum {

    /**
     * 未设置
     */
    NONE(0),
    /**
     * 用户
     */
    USER(1),
    /**
     * MEMBER
     */
    MEMBER(2),
    /**
     * SHOP
     */
    SHOP(3);

    /**
     * 枚举值
     */
    private final int code;


    BusinessTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
