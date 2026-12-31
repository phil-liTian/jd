package com.jd.mallcoo.cardvoucher.enums.Basic;

import com.jd.mallcoo.cardvoucher.enums.CommonEnum;

/**
 * 微信卡券状态
 */
public enum WXCouponState implements CommonEnum {

    /**
     * 无意义的，防止某些序列化工具在序列化时报错
     */
    None(0, "无意义的，防止某些序列化工具在序列化时报错"),

    /**
     * 正常
     */
    NORMAL(1, "正常"),

    /**
     * 已核销
     */
    CONSUMED(2, "已核销"),

    /**
     * 已过期
     */
    EXPIRE(3, "已过期"),

    /**
     * 转赠中
     */
    GIFTING(4, "转赠中"),

    /**
     * 转赠成功
     */
    GIFT_SUCC(5, "转赠成功"),

    /**
     * 转赠超时
     */
    GIFT_TIMEOUT(6, "转赠超时"),

    /**
     * 已删除
     */
    DELETE(7, "已删除"),

    /**
     * 已失效
     */
    UNAVAILABLE(8, "已失效");

    private final int code;
    private final String desc;

    WXCouponState(int code, String desc) {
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
