package com.jd.mallcoo.crm.enums;

/**
 * 清除积分截止年类型
 *
 * @author gelian
 * @date 2020/9/1 20:05
 */
public enum BonusClearYearEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 本年度
     */
    CURRENT_YEAR(1, "本年度"),

    /**
     * 去年
     */
    LAST_YEAR(2, "去年"),

    /**
     * 前年
     */
    BEFORE_YEAR(3, "前年");

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    BonusClearYearEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }
}
