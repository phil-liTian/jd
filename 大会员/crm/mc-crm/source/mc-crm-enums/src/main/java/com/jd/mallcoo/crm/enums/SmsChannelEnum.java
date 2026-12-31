package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
public enum SmsChannelEnum {
    /**
     * 未配置
     */
    NONE(0),
    /**
     * 猫酷开放平台短信接口
     */
    MallcooOpen(1);
    /**
     * 枚举值
     */
    private final int code;

    private static final SmsChannelEnum[] VALUES = SmsChannelEnum.values();

    SmsChannelEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static SmsChannelEnum getEnum(int code) {
        for (SmsChannelEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
