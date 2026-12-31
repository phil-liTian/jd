package com.jd.mallcoo.mp.user.enums;

/**
 * @author damon
 * @date 2020-08-17
 */
public enum PayTypeEnum {
    /**
     * 未知
     */
    UN_PAID(0, "未知"),

    /**
     * 现金
     */
    CASH(1, "现金"),

    /**
     * 支付宝
     */
    ALIPAY(2, "支付宝");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    PayTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static PayTypeEnum getEnum(int code) {
        for (PayTypeEnum e : PayTypeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
