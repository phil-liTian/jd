package com.jd.mallcoo.tuan.common.enums;

/**
 * 券使用状态
 */
public enum UseCouponState implements CommonEnum {
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),
    Used(1, "已使用"),
    Expire(2, "已过期"),
    Normal(3, "未使用"),
    Donation(4, "转赠"),
    GroupbuyCancel(5, "已作废"),
    Abandoned(6, "废弃");

    private final int code;
    private final String desc;

    UseCouponState(int code, String desc) {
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
