package com.jd.mallcoo.crm.enums;

/**
 * 是否有子女枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public enum HasChildrenEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 否
     */
    NO(1, "否"),
    /**
     * 是
     */
    YES(2, "是"),
    /**
     * 保密
     */
    SECRET(3, "保密");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final HasChildrenEnum[] VALUES = HasChildrenEnum.values();

    HasChildrenEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static HasChildrenEnum getEnum(int code) {
        for (HasChildrenEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
