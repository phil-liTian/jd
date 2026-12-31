package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public enum DeleteEnum {

    /**
     * 否
     */
    NO(0),
    /**
     * 是
     */
    YES(1);
    /**
     * 枚举值
     */
    private final int code;

    private static final DeleteEnum[] VALUES = DeleteEnum.values();

    DeleteEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static DeleteEnum getEnum(int code) {
        for (DeleteEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
