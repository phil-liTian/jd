package com.jd.mallcoo.tuan.common.enums;

/**
 * 发券状态
 */
public enum SendCouponStatus implements CommonEnum {
    /**
     * 空
     */
    None(0, ""),

    /**
     * 未发券
     */
    Waiting(10, "未发券"),

    /**
     * 发券失败
     */
    Fail(20, "发券失败"),

    /**
     * 已发券
     */
    Success(30, "已发券"),

    /**
     * 部分发券
     */
    Partial(40, "部分发券"),

    /**
     * 发券中
     */
    Delivering(50, "发券中");

    private final int code;
    private final String desc;

    SendCouponStatus(int code, String desc) {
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
