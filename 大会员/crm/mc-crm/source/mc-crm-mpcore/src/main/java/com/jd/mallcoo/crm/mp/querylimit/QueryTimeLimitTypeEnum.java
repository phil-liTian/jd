package com.jd.mallcoo.crm.mp.querylimit;

/**
 * 时间限制的业务枚举
 *
 * @author yuanchengman
 * @date 2021-01-27
 */
public enum QueryTimeLimitTypeEnum {

    /**
     * 消费记录
     */
    CONSUME_RECORD(101, "消费记录"),
    /**
     * 积分记录
     */
    POINT_RECORD(102, "积分记录");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    QueryTimeLimitTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    private static final QueryTimeLimitTypeEnum[] VALUES = QueryTimeLimitTypeEnum.values();

    public static QueryTimeLimitTypeEnum getEnum(int code) {
        for (QueryTimeLimitTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
