package com.jd.mallcoo.custom.core.client.shopping.dto;

import java.util.List;

public class GetOrderInfoBatchRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 订单ID
     */
    private List<Long> orderIds;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    public List<Long> getOrderIds() {
        return orderIds;
    }

    public void setOrderIds(List<Long> orderIds) {
        this.orderIds = orderIds;
    }
}
