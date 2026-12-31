package com.jd.mallcoo.crm.enums;

/**
 * @author zzc
 */
public enum GradeTypeEnum {
    /**
     * 未设置
     */
    NONE(0,"未设置"),
    /**
     *升级
     */
    UPGRADE(1,"升级"),
    /**
     * 降级
     */
    DEGRADE(2,"降级"),
    /**
     * 保级
     */
    GRADING(3,"保级");


    GradeTypeEnum(int code, String desc) {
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

    private static final GradeTypeEnum[] VALUES = GradeTypeEnum.values();

    public static GradeTypeEnum getEnum(int code) {
        for (GradeTypeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
