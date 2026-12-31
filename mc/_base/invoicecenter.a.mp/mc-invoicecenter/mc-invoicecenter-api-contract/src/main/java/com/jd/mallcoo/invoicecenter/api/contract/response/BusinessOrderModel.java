package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/23 15:53
 * @desc : 合并订单信息
 */
public class BusinessOrderModel {
    /**
     * 线上车场订单号
     */
    @JsonProperty("OrderNo")
    private String OrderNo;

    /**
     * 支付单号
     */
    @JsonProperty("PayNo")
    private String PayNo;

    /**
     * 线下车场订单号
     */
    @JsonProperty("OfflineOrderNo")
    private String OfflineOrderNo;

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public String getPayNo() {
        return PayNo;
    }

    public void setPayNo(String payNo) {
        PayNo = payNo;
    }

    public String getOfflineOrderNo() {
        return OfflineOrderNo;
    }

    public void setOfflineOrderNo(String offlineOrderNo) {
        OfflineOrderNo = offlineOrderNo;
    }
}
