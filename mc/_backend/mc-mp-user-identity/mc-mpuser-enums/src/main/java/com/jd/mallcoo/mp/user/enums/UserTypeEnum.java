package com.jd.mallcoo.mp.user.enums;

/**
 * 用户类型枚举
 *
 * @author damon
 * @date 2020-08-12
 */
public enum UserTypeEnum {

    /**
     * 内部用户
     */
    INNER_USER(1, "内部用户"),

    /**
     * 单商场用户
     */
    MALL_USER(2, "单商场用户"),

    /**
     * 单商户用户
     */
    SHOP_USER(3, "单商户用户"),

    /**
     * 多商场用户
     */
    GROUP_MALL_USER(4, "多商场用户"),

    /**
     * 连锁商户用户
     */
    GROUP_SHOP_USER(5, "连锁商户用户"),

    /**
     * 运营用户
     */
    OPERATION_USER(6, "运营用户"),

    /**
     * 供应商
     */
    SUPPLIER_USER(7, "供应商"),

    /**
     * 集团用户
     */
    MALL_GROUP_USER(8, "集团用户");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    UserTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static UserTypeEnum getEnum(int code) {
        for (UserTypeEnum e : UserTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }

    /**
     * 用户类型是否是内部用户
     */
    public boolean isInnerUser() {
        return this == UserTypeEnum.INNER_USER;
    }

    /**
     * 用户类型是否是运营用户
     */
    public boolean isOptionUser() {
        return this == UserTypeEnum.OPERATION_USER;
    }

    /**
     * 用户类型是否是公司用户
     */
    public boolean isCompanyUser() {
        return this == UserTypeEnum.OPERATION_USER
                || this == UserTypeEnum.INNER_USER;
    }

    /**
     * 用户类型是否是集团层用户
     */
    public boolean isGroupType() {
        return this == UserTypeEnum.OPERATION_USER
                || this == UserTypeEnum.MALL_GROUP_USER;
    }

    /**
     * 用户类型是否是商场层用户
     */
    public boolean isMallType() {
        return this == UserTypeEnum.MALL_USER
                || this == UserTypeEnum.GROUP_MALL_USER
                || this == UserTypeEnum.OPERATION_USER
                || this == UserTypeEnum.MALL_GROUP_USER;
    }

    /**
     * 用户类型是否是商户层用户
     */
    public boolean isShopType() {
        return this == UserTypeEnum.SHOP_USER
                || this == UserTypeEnum.GROUP_SHOP_USER;
    }

    /**
     * 用户类型是否是商场层用户(不包含运营用户)
     */
    public boolean isMallType2() {
        return this == UserTypeEnum.MALL_USER
                || this == UserTypeEnum.GROUP_MALL_USER
                || this == UserTypeEnum.MALL_GROUP_USER;
    }
}
