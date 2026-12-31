package com.jd.mallcoo.mp.user.auth.enums;

public enum CMSUserType {
    /**
     * 内部用户|1
     */
    InnerUser(1),

    /**
     * 单商场用户|2
     */
    MallUser(2),

    /**
     * 单商户用户|3
     */
    ShopUser(3),

    /**
     * 多商场用户|4
     */
    GroupMallUser(4),

    /**
     * 连锁商户用户|5
     */
    GroupShopUser(5),

    /**
     * 运营用户|6
     */
    OperatingUser(6),

    /**
     * 供应商|7
     */
    SupplierUser(7),

    /**
     * 集团用户|8
     */
    MallGroupUser(8);

    private int code;

    CMSUserType(Integer code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }
}
