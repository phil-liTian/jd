package com.jd.mallcoo.custom.core.client.tuan.dto;

import java.util.List;

public class QueryRefundOrderResponse {
    private Long tuanId;
    /**
     * 消费金额
     */
    private Double cash;
    /**
     * 消耗积分
     */
    private Double score;
    private List<RefundOrderItem> refundOrderItemList;

    public Double getCash() {
        return cash;
    }

    public void setCash(Double cash) {
        this.cash = cash;
    }

    public Double getScore() {
        return score;
    }

    public void setScore(Double score) {
        this.score = score;
    }

    public Long getTuanId() {
        return tuanId;
    }

    public void setTuanId(Long tuanId) {
        this.tuanId = tuanId;
    }

    public List<RefundOrderItem> getRefundOrderItemList() {
        return refundOrderItemList;
    }

    public void setRefundOrderItemList(List<RefundOrderItem> refundOrderItemList) {
        this.refundOrderItemList = refundOrderItemList;
    }

    public static  class RefundOrderItem{
    private String orderItemId;

        public String getOrderItemId() {
            return orderItemId;
        }

        public void setOrderItemId(String orderItemId) {
            this.orderItemId = orderItemId;
        }
    }
}
