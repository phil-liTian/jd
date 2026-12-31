package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public enum ConveyanceEnum {

    /**
     * 未配置
     */
    NONE(0, ""),
    /**
     * 地铁
     */
    Metro(1, "地铁"),
    /**
     * 公交
     */
    Bus(2, "公交"),
    /**
     * 自驾
     */
    Car(3,"自驾"),
    /**
     * 骑行
     */
    Bike(4,"骑行"),
    /**
     * 步行
     */
    Walk(5, "步行");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final ConveyanceEnum[] VALUES = ConveyanceEnum.values();

    ConveyanceEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static ConveyanceEnum getEnum(int code) {
        for (ConveyanceEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
