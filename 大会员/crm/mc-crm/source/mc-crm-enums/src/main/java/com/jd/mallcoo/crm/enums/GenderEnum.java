package com.jd.mallcoo.crm.enums;

/**
 * 性别
 *
 * @author yuanchengman
 * @date 2021-09-23
 */
public enum GenderEnum implements CommonEnum {
    /**
     * 未知
     */
    NONE(0, "未知"),
    /**
     * 男
     */
    MALE(1, "男"),
    /**
     * 女
     */
    FEMALE(2, "女");

    private final int code;

    private final String desc;

    GenderEnum(int code, String desc) {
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
