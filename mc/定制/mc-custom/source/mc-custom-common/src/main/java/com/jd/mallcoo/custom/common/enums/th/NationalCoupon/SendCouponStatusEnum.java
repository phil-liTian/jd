package com.jd.mallcoo.custom.common.enums.th.NationalCoupon;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2025/8/29
 */
public enum SendCouponStatusEnum implements CommonEnum {
    /**
     * 未处理
     */
    NONE(0,"未处理"),
    /**
     * 失败
     */
    FAIL(1,"失败"),
    /**
     * 成功
     */
    SUCCESS(2,"成功"),

    TIMEOUT(3,"超时");
    private final int code;
    private final String desc;
    SendCouponStatusEnum(int code, String desc) {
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
