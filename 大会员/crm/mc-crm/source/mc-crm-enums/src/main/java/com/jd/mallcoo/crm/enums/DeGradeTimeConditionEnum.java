package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 降级条件
 */
public enum DeGradeTimeConditionEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     *最近一年
     */
    RECENTLYONEYEAR(1),
    /**
     * 本财年
     */
    FISCALYEAR(2),
    /**
     * 变为当前等级之日起N年内或者N月内
     */
    CURRENTTOTALYEAR(3);

    private int code;

    DeGradeTimeConditionEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final DeGradeTimeConditionEnum[] VALUES = DeGradeTimeConditionEnum.values();

    public static DeGradeTimeConditionEnum getEnum(int code) {
        for (DeGradeTimeConditionEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
