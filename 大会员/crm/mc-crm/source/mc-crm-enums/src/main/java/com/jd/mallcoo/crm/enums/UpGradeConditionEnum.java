package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 * 升级条件
 */
public enum UpGradeConditionEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * 金额大于等于
     */
    MONEYGREATER(1),
    /**
     * 积分大于等于
     */
    BONUSGREATER(2),
    /**
     * 消费积分大于等于
     */
    CONSUMEBONUSGREATER(3);

    private int code;

    UpGradeConditionEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return this.code;
    }

    private static final UpGradeConditionEnum[] VALUES = UpGradeConditionEnum.values();
    public static UpGradeConditionEnum getEnum(int code) {
        for (UpGradeConditionEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
