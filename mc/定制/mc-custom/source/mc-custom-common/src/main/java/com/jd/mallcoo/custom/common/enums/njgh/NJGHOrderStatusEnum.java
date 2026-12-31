package com.jd.mallcoo.custom.common.enums.njgh;

import com.jd.mallcoo.custom.common.enums.CommonEnum;

/**
 * 南京光环来宾楼 - 预约订单状态枚举
 *
 * @author liuxiaoqing45
 */
public enum NJGHOrderStatusEnum implements CommonEnum {

    /**
     * 待支付（20分钟超时自动取消）
     */
    PENDING_PAYMENT(1, "待支付"),

    /**
     * 待核销（已支付，等待到场核销）
     */
    PENDING_VERIFICATION(2, "待核销"),

    /**
     * 已核销
     */
    VERIFIED(3, "已核销"),

    /**
     * 已取消（用户主动取消或超时自动取消）
     */
    CANCELLED(4, "已取消"),

    /**
     * 已过期（预约日期已过，未核销且未取消）
     */
    EXPIRED(5, "已过期"),

    /**
     * 已退款
     */
    REFUNDED(6, "已退款"),

    /**
     * 部分取消（部分子单已取消/退款，仍有未取消子单）
     */
    PARTIALLY_CANCELLED(7, "部分取消"),

    /**
     * 部分退款（部分子单已退款，仍有未退款子单）
     */
    PARTIAL_REFUND(8, "部分退款"),

    /**
     * 取消支付（待支付状态下取消，未实际支付）
     */
    CANCELLED_PAYMENT(9, "取消支付"),

    /**
     * 部分核销（子单下多个code，部分已核销，部分未核销）
     */
    PARTIALLY_VERIFIED(10, "部分核销");

    private final int code;
    private final String desc;

    NJGHOrderStatusEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() { return code; }

    @Override
    public String getDesc() { return desc; }
}