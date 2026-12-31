package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
public enum ShopTypeEnum {
    /**
     * 未知
     */
    NONE(0, ""),
    /**
     * 普通
     */
    NORMAL(1, "普通"),
    /**
     * 餐饮
     */
    RESTAURANT(2, "餐饮"),
    /**
     * 影院
     */
    CINEMA(3, "影院"),
    /**
     * KTV
     */
    KTV(4, "KTV"),
    /**
     * 冰场
     */
    SKATING_RINK(5, "冰场");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    ShopTypeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ShopTypeEnum getEnum(int code) {
        for (ShopTypeEnum e : ShopTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
