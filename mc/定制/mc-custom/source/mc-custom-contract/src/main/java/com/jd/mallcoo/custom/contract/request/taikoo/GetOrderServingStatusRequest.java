package com.jd.mallcoo.custom.contract.request.taikoo;


import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;


public class GetOrderServingStatusRequest extends BaseMallIDRequest {
    /**
     * 订单id
     */
    private String orderId;

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }
}
