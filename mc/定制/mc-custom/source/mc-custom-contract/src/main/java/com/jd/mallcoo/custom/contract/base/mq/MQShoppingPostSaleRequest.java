package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-03
 */
public class MQShoppingPostSaleRequest{

    /**
     * 商场mallId
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * orderId
     */
    @JsonProperty("OrderID")
    private long orderId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getOrderId() {
        return orderId;
    }

    public void setOrderId(long orderId) {
        this.orderId = orderId;
    }
}
