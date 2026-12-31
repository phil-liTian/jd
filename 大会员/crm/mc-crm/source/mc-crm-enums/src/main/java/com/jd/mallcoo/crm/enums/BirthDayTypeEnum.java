package com.jd.mallcoo.crm.enums;

public enum BirthDayTypeEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /// <summary>
    /// 生日当天
    /// </summary>
    /**
     * 生日当天
     */
    BirthDayIntraday(1,"生日当天"),
    /// <summary>
    /// 生日当月
    /// </summary>
    /**
     * 生日当月
     */
    BirthDayTheMonth(2,"生日当月"),

    /// <summary>
    /// 生日当周
    /// </summary>
    /**
     * 生日当周
     */
    BirthDayTheWeek (3,"生日当周"),
    ;
    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    BirthDayTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
