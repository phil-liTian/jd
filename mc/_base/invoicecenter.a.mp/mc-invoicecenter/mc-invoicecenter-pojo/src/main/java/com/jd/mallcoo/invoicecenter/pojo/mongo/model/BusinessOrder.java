package com.jd.mallcoo.invoicecenter.pojo.mongo.model;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 14:19
 * @desc : 文件描述
 */
public class BusinessOrder {
    /**
     *  线上车场订单号
     */
    @Field("OrderNo")
    private String OrderNo;
    /**
     * 支付单号
     */
    @Field("PayNo")
    private String PayNo;
    /**
     * 线下车场订单号
     */
    @Field("OfflineOrderNo")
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
