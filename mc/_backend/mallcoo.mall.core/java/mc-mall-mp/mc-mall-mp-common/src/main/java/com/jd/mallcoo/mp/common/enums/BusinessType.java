package com.jd.mallcoo.mp.common.enums;

/**
 * 业务池类型
 * 对应 .NET: BusinessType
 */
public enum BusinessType {
    /**
     * 未配置
     */
    UnKnwon(0, "未配置"),

    /**
     * 会员池
     */
    MemberPool(1, "会员池"),

    /**
     * 积分池
     */
    BonusPool(2, "积分池"),

    /**
     * 会员积分池
     */
    MemberBonusPool(3, "会员积分池");

    private final int value;
    private final String desc;

    BusinessType(int value, String desc) {
        this.value = value;
        this.desc = desc;
    }

    public int getValue() {
        return value;
    }

    public String getDesc() {
        return desc;
    }

    public static BusinessType fromValue(int value) {
        for (BusinessType type : values()) {
            if (type.value == value) {
                return type;
            }
        }
        return UnKnwon;
    }
}
