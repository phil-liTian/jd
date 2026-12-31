package com.jd.mallcoo.crm.enums;

/**
 * 业务表类型枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-10
 */
public enum BusTypeEnum {
    /**
     * 未设置
     */
    NONE(0, "未设置"),
    /**
     * 用户
     */
    USER(1, "用户"),
    /**
     * 会员
     */
    MEMBER(2, "会员"),
    /**
     * 商户
     */
    SHOP(3, "商户");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final BusTypeEnum[] VALUES = BusTypeEnum.values();

    BusTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static BusTypeEnum getEnum(int code) {
        for (BusTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
