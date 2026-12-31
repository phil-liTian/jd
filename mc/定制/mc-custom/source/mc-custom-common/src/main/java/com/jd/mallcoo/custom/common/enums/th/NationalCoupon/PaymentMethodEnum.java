package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025-07-29
 */
public enum PaymentMethodEnum implements CommonEnum {
    /**
     * 纯积分
     */
    POINT(1,"纯积分"),

    /**
     * 积分加金额
     */
    POINT_AND_AMOUNT(2, "积分加金额"),

    /**
     * 积分加金额
     */
    FREE(3, "免费");
    private final int code;
    private final String desc;

    PaymentMethodEnum(int code, String desc) {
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
