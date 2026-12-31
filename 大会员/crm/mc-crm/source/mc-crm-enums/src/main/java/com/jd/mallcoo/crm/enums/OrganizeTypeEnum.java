package com.jd.mallcoo.crm.enums;

/**
 * 集团类型
 *
 * @author YUANCHENGMAN
 * @date 2020-08-26
 */
public enum OrganizeTypeEnum {

    /**
     *未配置
     */
    NONE(0),
    /**
     *会员池、积分池统一
     */
    MEMBER_AND_BONUS(1),
    /**
     * 会员池、积分池分开
     */
    MEMBER_OR_BONUS(2),
    /**
     * 每个项目独享会员积分体系
     */
    MEMBER_AND_BONUS_FOR_PROJECT(3);

    /**
     * 枚举值
     */
    private final int code;

    private static final OrganizeTypeEnum[] VALUES = OrganizeTypeEnum.values();

    OrganizeTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static OrganizeTypeEnum getEnum(int code) {
        for (OrganizeTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
