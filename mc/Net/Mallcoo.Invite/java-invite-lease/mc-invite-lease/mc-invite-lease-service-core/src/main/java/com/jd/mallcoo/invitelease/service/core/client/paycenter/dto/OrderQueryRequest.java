package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

public class OrderQueryRequest {

    public OrderQueryRequest(long mallId, String orderNo) {
        this.mallId = mallId;
        this.orderNo = orderNo;
    }

    /**
     * 商场Id
     */
    private long mallId;
    /**
     * 支付单号或退款单号
     */
    public String orderNo;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

}
