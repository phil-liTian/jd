package com.jd.mallcoo.crm.enums;

/**
 * 婚姻状况枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public enum MaritalEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 未婚
     */
    UNMARRIED(1, "未婚"),
    /**
     * 已婚
     */
    MARRIED(2, "已婚"),
    /**
     * 保密
     */
    SECRET(3, "保密");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final MaritalEnum[] VALUES = MaritalEnum.values();

    MaritalEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MaritalEnum getEnum(int code) {
        for (MaritalEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
