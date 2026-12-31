package com.jd.mallcoo.open.api.web.enums;

/**
 * 商户状态枚举
 *
 * @author converted from C#
 */
public enum ShopStatus {
    /**
     * 正常
     */
    NORMAL(1, "正常"),

    /**
     * 停用
     */
    DISABLED(0, "停用"),

    /**
     * 删除
     */
    DELETED(-1, "删除"),

    /**
     * 冻结
     */
    FREEZED(2, "冻结");

    private final int code;
    private final String description;

    ShopStatus(int code, String description) {
        this.code = code;
        this.description = description;
    }

    public int getCode() {
        return code;
    }

    public String getDescription() {
        return description;
    }

    public static ShopStatus fromCode(int code) {
        for (ShopStatus status : values()) {
            if (status.code == code) {
                return status;
            }
        }
        return NORMAL;
    }
}
