package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

/**
 * @author jiangzhiwei15
 */
public class CombineOrderStateQueryRequest {
    /**
     * 商场Id
     */
    private long mallId;
    /**
     * 支付单号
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
