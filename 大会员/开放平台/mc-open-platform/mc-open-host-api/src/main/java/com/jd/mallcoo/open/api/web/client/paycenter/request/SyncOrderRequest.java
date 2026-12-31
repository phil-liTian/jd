package com.jd.mallcoo.open.api.web.client.paycenter.request;

import lombok.Data;

import java.util.List;

/**
 * 同步订单请求
 */
@Data
public class SyncOrderRequest {
    /** 订单号 */
    private String orderId;
    /** 优惠金额（分） */
    private Integer totalDiscount;
    /** 使用券列表 */
    private List<Coupon> coupons;
    /** 应付金额（分） */
    private Integer payableAmount;

    /**
     * 优惠券信息
     */
    @Data
    public static class Coupon {
        /** 券码 */
        private String vCode;
        /** 券抵扣金额（分） */
        private Integer discount;
    }
}