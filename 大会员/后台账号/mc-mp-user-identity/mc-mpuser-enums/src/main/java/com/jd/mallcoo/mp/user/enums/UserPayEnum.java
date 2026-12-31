package com.jd.mallcoo.mp.user.enums;

/**
 * 付费类型枚举
 *
 * @author damon
 * @date 2020-08-12
 */
public enum UserPayEnum {

    /**
     * 未支付
     */
    UN_PAY(0, "未支付"),

    /**
     * 已支付
     */
    PAID(1, "已支付"),

    /**
     * 免费
     */
    FREE(2, "免费");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    UserPayEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static UserPayEnum getEnum(int code) {
        for (UserPayEnum e : UserPayEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
