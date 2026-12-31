package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 升级条件
 */
public enum UpGradeTimeConditionEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * 无时间限制
     */
    ALLTIME(1),
    /**
     * 最近一年
     */
    RECENTLYONEYEAR(2),
    /**
     * 当天
     */
    CURRENTDAY(3),
    /**
     * 当月
     */
    CURRENTMONTH(4),
    /**
     * 连续三个月
     */
    FORTHREEMONTH(11),
    /**
     * 本财年
     */
    FISCALYEAR(5),
    /**
     * 办卡之日起N年内
     */
    TOTALYEAR(6),
    /**
     * 变为当前等级之日起N年内或者N月内
     */
    CURRENTTOTALYEAR(7),
    /**
     * 最近30天
     */
    RECENTLYONETHIRTYDAYS(8),
    /**
     * 最近90天
     */
    RECENTLYONENINETYDAYS(9),

    /**
     * 最近180天
     */
    RECENTLYONE180DAYS(10),
    ;

    private int code;

    UpGradeTimeConditionEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }
    private static final UpGradeTimeConditionEnum[] VALUES = UpGradeTimeConditionEnum.values();
    public static UpGradeTimeConditionEnum getEnum(int code) {
        for (UpGradeTimeConditionEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
