package com.jd.mallcoo.enums.basic;

import com.jd.mallcoo.enums.CommonEnum;

/**
 * 券使用状态
 */
public enum UseCouponState implements CommonEnum {
    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 已使用|1
     */
    Used(1, "已使用"),

    /**
     * 已过期|2
     */
    Expire(2, "已过期"),

    /**
     * 未使用|3
     */
    Normal(3, "未使用"),

    /**
     * 转赠|4
     */
    Donation(4, "转赠"),

    /**
     * 领取撤销（券作废）|5
     */
    GroupbuyCancel(5, "已作废"),

    /**
     * 废弃|6
     */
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
