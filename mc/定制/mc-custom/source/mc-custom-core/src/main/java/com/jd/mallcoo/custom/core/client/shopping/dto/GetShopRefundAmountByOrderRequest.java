package com.jd.mallcoo.custom.core.client.shopping.dto;

public class GetShopRefundAmountByOrderRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 订单ID
     */
    private String refundOrderID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getRefundOrderID() {
        return refundOrderID;
    }

    public void setRefundOrderID(String refundOrderID) {
        this.refundOrderID = refundOrderID;
    }
}
