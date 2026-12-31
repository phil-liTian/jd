package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 16:41
 * @Desc TODO
 */
public enum CouponStackTypeEnum implements CommonEnum {
    /**
     * 可叠加券
     */
    STACKABLE(1, "可叠加券"),

    /**
     * 不可叠加券
     */
    NON_STACKABLE(2, "不可叠加券");

    /**
     * 类型码
     */
    private final int code;

    /**
     * 类型描述
     */
    private final String desc;

    CouponStackTypeEnum(int code, String desc) {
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
}
