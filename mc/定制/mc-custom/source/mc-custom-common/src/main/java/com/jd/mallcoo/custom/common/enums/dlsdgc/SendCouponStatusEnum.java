package com.jd.mallcoo.custom.common.enums.dlsdgc;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * @author liuxiaoqing45
 * @date 2022-03-14
 */
public enum SendCouponStatusEnum implements CommonEnum {

    SEND_COUPON_FAILED(-2,"发券失败"),
    SEND_COUPON_TIMEOUT(-1,"发券超时"),
    UN_SEND_COUPON(0,"未发券"),
    SENT_COUPON(1,"发券成功"),
    USE_COUPON(2,"核销成功"),
    USE_COUPON_FAILED(3,"核销失败");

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
