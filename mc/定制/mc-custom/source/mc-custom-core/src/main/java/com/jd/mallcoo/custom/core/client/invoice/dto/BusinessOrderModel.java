package com.jd.mallcoo.custom.core.client.invoice.dto;

public class BusinessOrderModel {

    
    public BusinessOrderModel(String orderNo, String payNo, String offlineOrderNo) {
        OrderNo = orderNo;
        PayNo = payNo;
        OfflineOrderNo = offlineOrderNo;
    }

    /**
     * 线上车场订单号
     */
    public String OrderNo;

    /**
     * 支付单号
     */
    public String PayNo;

    /**
     * 线下车场订单号
     */
    public String OfflineOrderNo;
}
