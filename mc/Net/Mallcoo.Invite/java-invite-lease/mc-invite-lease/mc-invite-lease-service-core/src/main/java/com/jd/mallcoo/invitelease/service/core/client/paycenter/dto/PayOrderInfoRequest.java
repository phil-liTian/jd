package com.jd.mallcoo.invitelease.service.core.client.paycenter.dto;

/**
 * 查询订单信息
 * @author jiangzhiwei15
 */
public class PayOrderInfoRequest {
    /**
     * 支付单或退款单ID
     */
    private long mallId;

    private long userId;

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    /**
     * 订单号
     */
    private String orderId;

    private Integer dataSource = 10;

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

    public Integer getDataSource() {
        return dataSource;
    }

    public void setDataSource(Integer dataSource) {
        this.dataSource = dataSource;
    }
}
