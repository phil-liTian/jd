package com.jd.mallcoo.crm.code.api;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;

/*
* 积分业务状态码（1001-2000）
* */
public enum BonusBizCodeEnum {

    Bonus_NOT_EXIST(1001, "积分不存在"),
    Bonus_FREEZE(1002, "积分已冻结"),
    Bonus_NOT_NORMAL(1003, "积分不存在或已冻结"),
    NO_BONUS_TACTIC(1004, "积分策略不存在"),
    ABOVE_LIMIT(1005,"积分超过上限"),
    BONUS_VALUE_ERROR(1006,"积分值错误"),
    BONUS_LESS_ERROR(1007,"积分不足"),
    NOT_GOON(1008,"不走后续逻辑"),
    ABOVE_LIMIT_REJECTED(1009,"积分超过上限驳回"),
    ;
    /**
     * 枚举值
     */
    private final int code;
    /**
     * 枚举描述
     */
    private final String desc;

    BonusBizCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MpBizCodeEnum getEnum(int code) {
        for (MpBizCodeEnum e : MpBizCodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
