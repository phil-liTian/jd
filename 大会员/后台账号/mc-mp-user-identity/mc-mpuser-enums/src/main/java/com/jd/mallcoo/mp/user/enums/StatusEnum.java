package com.jd.mallcoo.mp.user.enums;

/**
 * 数据状态枚举
 *
 * @author damon
 * @date 2020-08-12
 */
public enum StatusEnum {

    /**
     * 删除
     */
    DELETED(-1, "删除"),

    /**
     * 冻结
     */
    FREEZED(0, "冻结"),

    /**
     * 正常
     */
    NORMAL(1, "正常"),

    /**
     * 过期
     */
    EXPIRED(2, "过期");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    StatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static StatusEnum getEnum(int code) {
        for (StatusEnum e : StatusEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
