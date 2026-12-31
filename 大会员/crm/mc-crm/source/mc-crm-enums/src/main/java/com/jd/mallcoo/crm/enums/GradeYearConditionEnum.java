package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-03
 */
public enum GradeYearConditionEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 一年
     */
    ONE_YEAR(1,"一年"),
    /**
     * 两年
     */
    TWO_YEAR(2,"两年"),
    /**
     * 三年
     */
    THREE_YEAR(3,"三年"),
    /**
     * 四年
     */
    FOUR_YEAR(4,"四年"),
    /**
     * 五年
     */
    FIVE_YEAR(5,"五年"),
    /**
     * 3个月内
     */
    THREE_MONTH(63,"3个月"),
    /**
     * 6个月内
     */
    SIX_MONTH(66,"6个月"),
    /**
     * 9个月内
     */
    NINE_MONTH(69,"9个月"),
    /**
     * 自定义年
     */
    CUSTOM_YEAR(1000,"自定义年"),
    /**
     * 自定义月
     */
    CUSTOM_MONTH(1001,"自定义月"),
    /**
     * 自定义日
     */
    CUSTOM_DAY(1002,"自定义日");

    private final int code;
    private final String desc;

    GradeYearConditionEnum(int code,String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }
    public String getDesc() {
        return this.desc;
    }

    private static final GradeYearConditionEnum[] VALUES = GradeYearConditionEnum.values();
    public static GradeYearConditionEnum getEnum(int code) {
        for (GradeYearConditionEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
