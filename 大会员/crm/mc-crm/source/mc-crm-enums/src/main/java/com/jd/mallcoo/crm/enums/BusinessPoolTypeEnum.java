package com.jd.mallcoo.crm.enums;

/**
 * 业务池类型枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public enum BusinessPoolTypeEnum {
    /**
     * 未设置
     */
    NONE(0),
    /**
     * 会员池
     */
    MEMBER(1),
    /**
     * 积分池
     */
    BONUS(2),
    /**
     * 会员积分池
     */
    MEMBER_BONUS(3);

    /**
     * 枚举值
     */
    private final int code;

    private static final BusinessPoolTypeEnum[] VALUES = BusinessPoolTypeEnum.values();

    BusinessPoolTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static BusinessPoolTypeEnum getEnum(int code) {
        for (BusinessPoolTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }

    public static boolean isMemberPool(int code){
        return MEMBER.getCode() == code || MEMBER_BONUS.getCode() == code;
    }

    public static boolean isBonusPool(int code){
        return BONUS.getCode() == code || MEMBER_BONUS.getCode() == code;
    }
}
