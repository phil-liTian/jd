package com.jd.mallcoo.tuan.common.enums;

/**
 * 发券结果
 */
public enum DeliveryCouponResultStatus implements CommonEnum {
    None(0, ""),
    Success(1, "发券成功"),
    Fail(2, "发券失败"),
    Delivering(3, "发券中"),
    Partial(4, "部分发券成功");


    private final int code;
    private final String desc;

    DeliveryCouponResultStatus(int code, String desc) {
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
