package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 降级条件
 */
public enum DeGradeConditionEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 积分小于
     */
    BONUSLESS(1, "积分小于"),
    /**
     * 金额小于
     */
    MONEYLESS(2, "金额小于"),
    /**
     * 消费次数小于
     */
    CONSUMETIMELESS(3, "消费次数小于"),
    /**
     * 消费积分小于
     */
    CONSUMEBONUSLESS(4, "消费积分小于"),
    /**
     * 每日消费金额小于
     */
    DAYCONSUMELESS(5,"每日消费金额小于"),
    ;



    private final int code;

    private final String desc;

    public String getDesc() {
        return desc;
    }

    DeGradeConditionEnum(int code, String desc) {

        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }


    private static final DeGradeConditionEnum[] VALUES = DeGradeConditionEnum.values();

    public static DeGradeConditionEnum getEnum(int code) {
        for (DeGradeConditionEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
