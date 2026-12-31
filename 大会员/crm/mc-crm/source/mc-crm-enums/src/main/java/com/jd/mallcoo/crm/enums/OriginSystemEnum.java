package com.jd.mallcoo.crm.enums;

/**
 * 来源系统枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-08-25
 */
public enum OriginSystemEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 猫酷应用
     */
    MALLCOO(1, "猫酷应用"),
    /**
     * 支付宝App
     */
    ALIPAY(2, "支付宝App"),
    /**
     * 平安付
     */
    PINGANFU(3, "平安付"),
    /**
     * 新美大
     */
    MEITUAN(4, "新美大");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final OriginSystemEnum[] VALUES = OriginSystemEnum.values();

    OriginSystemEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static OriginSystemEnum getEnum(int code) {
        for (OriginSystemEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
