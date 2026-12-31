package com.jd.mallcoo.custom.core.client.tuan.dto;

import java.util.List;

public class QueryOrderResponse {
    private String orderId;
    private Long mallId;
    private Long tuanId;
    private String tuanName;
    private Integer tuanType;
    private Double totalPrice;
    private Double payCash;
    private Double usedScore;
    private List<OrderDetail> orderDetailList;
    

    public Double getPayCash() {
        return payCash;
    }

    public void setPayCash(Double payCash) {
        this.payCash = payCash;
    }

    public Double getUsedScore() {
        return usedScore;
    }

    public void setUsedScore(Double usedScore) {
        this.usedScore = usedScore;
    }

    public Double getTotalPrice() {
        return totalPrice;
    }

    public void setTotalPrice(Double totalPrice) {
        this.totalPrice = totalPrice;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getTuanId() {
        return tuanId;
    }

    public void setTuanId(Long tuanId) {
        this.tuanId = tuanId;
    }

    public String getTuanName() {
        return tuanName;
    }

    public void setTuanName(String tuanName) {
        this.tuanName = tuanName;
    }

    public Integer getTuanType() {
        return tuanType;
    }

    public void setTuanType(Integer tuanType) {
        this.tuanType = tuanType;
    }

    public List<OrderDetail> getOrderDetailList() {
        return orderDetailList;
    }

    public void setOrderDetailList(List<OrderDetail> orderDetailList) {
        this.orderDetailList = orderDetailList;
    }

    public static  class  OrderDetail{
        private String orderDetailId;

        public String getOrderDetailId() {
            return orderDetailId;
        }

        public void setOrderDetailId(String orderDetailId) {
            this.orderDetailId = orderDetailId;
        }
    }
}
