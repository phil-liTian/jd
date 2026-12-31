package com.jdd.mallcoo.crm.risk.control.enums;

/**
 * 白名单用户不受限类型
 *
 * @author yuanchengman
 * @date 2020-12-21
 */
public enum WhiteRuleUnlimitedEnum implements CommonEnum {
    NONE(0, "未设置"),
    RISK_BONUS_AND_BONUS_LIMIT(1, "异常积分规则&积分上限规则"),
    RISK_USER(2, "异常用户规则");

    private final int code;
    private final String desc;

    WhiteRuleUnlimitedEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
