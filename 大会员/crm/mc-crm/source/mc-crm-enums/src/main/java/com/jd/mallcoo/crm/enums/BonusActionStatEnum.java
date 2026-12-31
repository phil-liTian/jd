package com.jd.mallcoo.crm.enums;

/**
 * 统计类型
 * @author zzc
 */
public enum BonusActionStatEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 项目日统计
     */
    PROJECT_DAY(1, "项目日统计"),
    /**
     * 项目用户日统计
     */
    PROJECT_USER_DAY(2, "项目用户日统计"),
    /**
     * 商户日统计
     */
    SHOP_DAY(3, "商户日统计"),
    /**
     * 商户用户日统计
     */
    SHOP_USER_DAY(4, "商户用户日统计"),
    /**
     * 项目用户月统计
     */
    PROJECT_USER_MONTH(5, "项目用户月统计"),
    /**
     *商户用户月统计
     */
    SHOP_USER_MONTH(6, "商户用户月统计"),
    /**
     *项目
     */
    PROJECT_ALL(7, "项目全部统计");


    private final int code;
    private final String desc;

    BonusActionStatEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }
}
