package com.jd.mallcoo.crm.enums;

/**
 * 关注信息
 *
 * @author YUANCHENGMAN
 * @date 2020-09-22
 */
public enum FocusEnum implements CommonEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 衣服
     */
    CLOTHES(1, "衣服"),
    /**
     * 箱包鞋履
     */
    BAGSHOES(2, "箱包鞋履"),
    /**
     * 化妆护肤
     */
    COSMETICS(3, "化妆护肤"),
    /**
     * 珠宝首饰
     */
    JEWELRY(4, "珠宝首饰"),
    /**
     * 数码产品
     */
    DIGITAL(5, "数码产品"),
    /**
     * 家居个护
     */
    HOUSEHOLD(6, "家居个护"),
    /**
     * 美食
     */
    FOOD(7, "美食"),
    /**
     * 配饰
     */
    ACCESSORIES(8, "配饰"),
    /**
     * 母婴
     */
    MATERNAL(9, "母婴"),
    /**
     * 亲子
     */
    PARENTING(10, "亲子");

    /**
     * 枚举值
     */
    private final int code;
    private final String desc;

    private static final FocusEnum[] VALUES = FocusEnum.values();

    FocusEnum(int code, String desc) {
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

    public static FocusEnum getEnum(int code) {
        for (FocusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
