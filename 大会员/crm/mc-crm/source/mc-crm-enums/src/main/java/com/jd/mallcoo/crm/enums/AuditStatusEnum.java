package com.jd.mallcoo.crm.enums;

public enum AuditStatusEnum {

    /**
     * 未设置
     */
     NONE(0, "未设置"),
    /**
     *已通过
     */
    VERIFIED(1, "已通过"),
    /**
     *已关闭
     */
    CLOSED(2, "已关闭"),

    /**
     *待审核
     */
    UNAUDIT(3, "待审核");

    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    AuditStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    private static final AuditStatusEnum[] VALUES = AuditStatusEnum.values();

    public static AuditStatusEnum getEnum(int code) {
        for (AuditStatusEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
