package com.jd.mallcoo.crm.enums;

public enum CreaterStatusEnum {
    /**
     * 未配置
     */
    NONE(0, ""),
    /**
     * 待生成
     */
    NOT_GENERATE(1, "待生成"),
    /**
     * 生成中
     */
    UNDERWAY(2, "生成中"),
    /**
     * 已生成
     */
    SUCCEED(3, "已生成"),
    /**
     * 生成失败
     */
    FAILED(4,"生成失败");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final CreaterStatusEnum[] VALUES = CreaterStatusEnum.values();

    CreaterStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static CreaterStatusEnum getEnum(int code) {
        for (CreaterStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
