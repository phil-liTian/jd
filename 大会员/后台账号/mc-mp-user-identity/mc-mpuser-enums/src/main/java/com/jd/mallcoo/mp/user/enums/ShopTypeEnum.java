package com.jd.mallcoo.mp.user.enums;

/**
 * 商户类型枚举
 *
 * @author damon
 * @date 2020-08-14
 */
public enum ShopTypeEnum {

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

    /**
     * 枚举描述
     */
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

        throw new IllegalArgumentException();
    }
}
