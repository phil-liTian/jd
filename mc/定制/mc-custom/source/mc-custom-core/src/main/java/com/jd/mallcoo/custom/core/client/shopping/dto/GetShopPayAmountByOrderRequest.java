package com.jd.mallcoo.custom.core.client.shopping.dto;

public class GetShopPayAmountByOrderRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 订单ID
     */
    private String payOrderID;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public String getPayOrderID() {
        return payOrderID;
    }

    public void setPayOrderID(String payOrderID) {
        this.payOrderID = payOrderID;
    }
}
