package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

/**
 * 查询订单信息
 * @author jiangzhiwei15
 */
public class CombineOrderInfoRequest {
    /**
     * 支付单或退款单ID
     */
    private long mallId;

    /**
     * 订单号
     */
    private String orderId;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }
}
