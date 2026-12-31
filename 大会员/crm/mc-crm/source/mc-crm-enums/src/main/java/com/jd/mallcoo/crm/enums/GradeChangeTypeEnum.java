package com.jd.mallcoo.crm.enums;

public enum GradeChangeTypeEnum {
    /**
     * 未设置
     */
    NONE(0,"未设置"),
    /**
     * 自动升降级 | 1
     */
    AUTO_GRADE(1,"自动升降级"),
    /**
     * 手工调整 | 2
     */
    MANUAL_ADJUST(2,"手工调整");

    GradeChangeTypeEnum(int code, String desc) {
        this.code = code;
        this.desc=desc;
    }
    private final int code;
    private final String desc;

    public int getCode() {
        return this.code;
    }

    public String getDesc() {
        return this.desc;
    }

    private static final GradeChangeTypeEnum[] VALUES = GradeChangeTypeEnum.values();

    public static GradeChangeTypeEnum getEnum(int code) {
        for (GradeChangeTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
