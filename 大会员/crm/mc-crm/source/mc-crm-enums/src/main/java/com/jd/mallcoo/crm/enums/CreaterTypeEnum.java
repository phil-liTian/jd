package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-12
 */
public enum CreaterTypeEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * 积分对账单
     */
    BONUS_STATEMENT(1),
    /**
     * 即将清零积分预结算-按标准清零时间统计
     */
    CLEAR_PRE_BY_STANDARD_TIME(2),
    /**
     * 即将清零积分预结算-统计某个时间前过期的积分
     */
    CLEAR_PRE_BY_BEFORE_TIME(3),
    /**
     * 用户积分清零预计算报表
     */
    USER_PRE_CLEAR_BONUS(4);
    /**
     * 枚举值
     */
    private final int code;

    private static final CreaterTypeEnum[] VALUES = CreaterTypeEnum.values();

    CreaterTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static CreaterTypeEnum getEnum(int code) {
        for (CreaterTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
