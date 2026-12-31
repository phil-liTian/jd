package com.jd.mallcoo.crm.enums;

/**
 * @author YUANCHENGMAN
 * @date 2020-10-19
 */
public enum IncomeEnum {

    /**
     * 未设置
     */
    NONE(0, ""),
    /**
     * 3000以下
     */
    RANGE0_3000(1, "3000以下"),
    /**
     * 3000-5000
     */
    RANGE_3000_5000(2, "3000-5000"),
    /**
     * 5000-8000
     */
    RANGE_5000_8000(3, "5000-8000"),
    /**
     * 8000-15000
     */
    RANGE_8000_15000(4, "8000-15000"),
    /**
     * 15000-20000
     */
    RANGE_15000_20000(5, "15000-25000"),
    /**
     * 25000以上
     */
    RANGE_25000(6, "25000以上"),
    /**
     * 保密
     */
    SECRET(7, "保密");

    /**
     * 枚举值
     */
    private final int code;

    private final String desc;

    private static final IncomeEnum[] VALUES = IncomeEnum.values();

    IncomeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static IncomeEnum getEnum(int code) {
        for (IncomeEnum e : VALUES) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException("枚举值错误");
    }
}
