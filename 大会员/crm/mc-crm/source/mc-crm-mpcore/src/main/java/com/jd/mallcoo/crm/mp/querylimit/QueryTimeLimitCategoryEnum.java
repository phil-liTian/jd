package com.jd.mallcoo.crm.mp.querylimit;

/**
 * 时间限制的类型枚举
 *
 * @author yuanchengman
 * @date 2021-02-18
 */
public enum QueryTimeLimitCategoryEnum {
    /**
     * 消费记录
     */
    QUERY(1, "查询"),
    /**
     * 积分记录
     */
    EXPORT(2, "导出");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    QueryTimeLimitCategoryEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    private static final QueryTimeLimitCategoryEnum[] VALUES = QueryTimeLimitCategoryEnum.values();

    public static QueryTimeLimitCategoryEnum getEnum(int code) {
        for (QueryTimeLimitCategoryEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
