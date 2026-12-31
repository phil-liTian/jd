package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-09-07
 */
public enum OpenConfigPlatformTypeEnum {

    /**
     * 未配置
     */
    NONE(0),
    /**
     * 猫酷
     */
    MALLCOO(1);

    /**
     * 枚举值
     */
    private final int code;

    private static final OpenConfigPlatformTypeEnum[] VALUES = OpenConfigPlatformTypeEnum.values();

    OpenConfigPlatformTypeEnum(int code) {
        this.code = code;
    }

    public int getCode() {
        return code;
    }

    public static OpenConfigPlatformTypeEnum getEnum(int code) {
        for (OpenConfigPlatformTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
