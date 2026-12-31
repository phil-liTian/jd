package com.jd.mallcoo.crm.enums;

/**
 * 学历枚举
 *
 * @author YUANCHENGMAN
 * @date 2020-09-02
 */
public enum EducationEnum {
    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 初中
     */
    MIDDLE_SCHOOL(1, "初中"),
    /**
     * 高中
     */
    HIGH_SCHOOL(2, "高中"),
    /**
     * 本科
     */
    UNERGRADUATE(3, "本科"),
    /**
     * 专科
     */
    JUNIOR_COLLEGE(4, "专科"),
    /**
     * 研究生
     */
    POSTGRADUATE(5, "研究生"),
    /**
     * 博士
     */
    DOCTOR(6, "博士"),
    /**
     * 保密
     */
    SECRET(7, "保密");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final EducationEnum[] VALUES = EducationEnum.values();

    EducationEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static EducationEnum getEnum(int code) {
        for (EducationEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
