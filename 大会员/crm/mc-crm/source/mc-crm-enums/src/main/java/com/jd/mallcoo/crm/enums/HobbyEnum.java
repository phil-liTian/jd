package com.jd.mallcoo.crm.enums;

/**
 * 业务爱好
 *
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public enum HobbyEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 运动健身
     */
    SPORTS(1, "运动健身"),
    /**
     * DIY
     */
    DI(2, "DIY"),
    /**
     * 看电影
     */
    MOVIE(3, "看电影"),
    /**
     * 吃美食
     */
    FOOD(4, "吃美食"),
    /**
     * 美容护肤
     */
    COSMETICS(5, "美容护肤"),
    /**
     * 逛街购物
     */
    SHOPPING(6, "逛街购物"),
    /**
     * 摄影
     */
    PHOTOGRAPHY(7, "摄影"),
    /**
     * 旅行
     */
    TRAVEL(8, "旅行");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final HobbyEnum[] VALUES = HobbyEnum.values();

    HobbyEnum(int code, String desc) {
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

    public static HobbyEnum getEnum(int code) {
        for (HobbyEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
