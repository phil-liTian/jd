package com.jd.mallcoo.cardvoucher.enums.SendCoupon;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 后台发券对象
 */
public enum MpSendCouponObject implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 会员卡级别
     */
    MemberCard(1, "会员卡级别"),

    /**
     * 消费金额
     */
    ConsumeMoney(2, "消费金额"),

    /**
     * 积分
     */
    Points(3, "积分"),

    /**
     * 自定义
     */
    Custom(4, "自定义");

    private final int code;
    private final String desc;

    MpSendCouponObject(int code, String desc) {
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
