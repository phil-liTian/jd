package com.jd.mallcoo.custom.contract.base.mq;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-07
 */
public class MQShoppingPostSaleReturnRequest {

    /**
     * 商场mallId
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * orderId
     */
    @JsonProperty("ReturnOrderID")
    private long returnOrderID;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getReturnOrderID() {
        return returnOrderID;
    }

    public void setReturnOrderID(long returnOrderID) {
        this.returnOrderID = returnOrderID;
    }
}
