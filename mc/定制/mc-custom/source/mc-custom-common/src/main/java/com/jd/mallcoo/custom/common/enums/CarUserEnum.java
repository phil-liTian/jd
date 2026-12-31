package com.jd.mallcoo.custom.common.enums;


/**
 * 月租车类型
 */
public enum CarUserEnum implements CommonEnum{
    /**
     * 普通用户
     */
    ORDINARY_USER(1, "普通用户"),
    /**
     * 内部员工
     */
    INTERNAL_USER(2, "内部员工"),
    /**
     * 租户员工
     */
    TENANT_USER(3, "租户员工");

    private final int code;
    private final String desc;

    CarUserEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }

    public static String getDesc(int code) {
        CarUserEnum[] prints = CarUserEnum.values();
        for (CarUserEnum or : prints) {
            if (or.getCode() == code) {
                return or.getDesc();
            }
        }
        return null;
    }

    public static CarUserEnum getEnum(int code) {
        CarUserEnum[] o = CarUserEnum.values();
        for (CarUserEnum or : o) {
            if (or.getCode() == code) {
                return or;
            }
        }
        return null;
    }
}
