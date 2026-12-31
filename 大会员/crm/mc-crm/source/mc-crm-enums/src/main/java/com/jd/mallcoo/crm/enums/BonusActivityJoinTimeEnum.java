package com.jd.mallcoo.crm.enums;

/**
 * @author gelian
 * @date 2020/9/11 14:04
 */
public enum BonusActivityJoinTimeEnum {

    /**
     * 全部
     */
    ALL(1),

    /**
     * 每月
     */
    THE_MONTH(2),

    /**
     * 每周
     */
    WEEKLY(3),

    ;
    private final int code;

    public int getCode() {
        return this.code;
    }

    private static final BonusActivityJoinTimeEnum[] VALUES = BonusActivityJoinTimeEnum.values();

    public static BonusActivityJoinTimeEnum getEnum(int code) {
        for (BonusActivityJoinTimeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
    BonusActivityJoinTimeEnum(int code) {
        this.code = code;
    }
}
