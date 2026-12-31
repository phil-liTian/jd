package com.jd.mallcoo.crm.enums;

/**
 * 活动喜好
 *
 * @author YUANCHENGMAN
 * @date 2020-09-23
 */
public enum ActiveInterestEnum implements CommonEnum {

    /**
     * 未知
     */
    NONE(0, ""),
    /**
     * 美容养生
     */
    Beauty(1,"美容养生"),
    /**
     * K歌
     */
    KTV(2,"K歌"),
    /**
     * 聚餐
     */
    Dine(3,"聚餐"),
    /**
     * 看电影
     */
    Movie(4,"看电影");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final ActiveInterestEnum[] VALUES = ActiveInterestEnum.values();

    ActiveInterestEnum(int code, String desc) {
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

    public static ActiveInterestEnum getEnum(int code) {
        for (ActiveInterestEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
