package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/6/4 16:47
 * @Desc TODO
 */
public enum CouponVerificationOrderStatusEnum implements CommonEnum {
    /**
     * 核销成功
     */
    VERIFIED(1, "核销成功"),

    /**
     * 已取消
     */
    CANCELLED(3, "已撤销");

    /**
     * 类型码
     */
    private final int code;

    /**
     * 类型描述
     */
    private final String desc;

    CouponVerificationOrderStatusEnum(int code, String desc) {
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
