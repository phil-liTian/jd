package com.jd.mallcoo.open.enums;

/**
 * @author fanweihua3
 */

public enum StatusEnum {

    /**
     * 删除
     */
    Deleted(-1, "删除"),

    /**
     * 冻结
     */
    Freeze(0, "冻结"),

    /**
     * 正常
     */
    Normal(1, "正常");

    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;


    StatusEnum(Integer code, String desc) {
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

        return null;
    }
}
