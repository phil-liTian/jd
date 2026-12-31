package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 券使用状态
 */
public enum UseCouponState implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 已使用
     */
    Used(1, "已使用"),

    /**
     * 已过期
     */
    Expire(2, "已过期"),

    /**
     * 未使用
     */
    Normal(3, "未使用"),

    /**
     * 转赠
     */
    Donation(4, "转赠"),

    /**
     * 领取撤销（券作废）
     */
    GroupbuyCancel(5, "已作废"),

    /**
     * 废弃（发券时选择必须全部成功才能成功，但是有部分失败。成功的那部分状态就变为废弃啦）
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
