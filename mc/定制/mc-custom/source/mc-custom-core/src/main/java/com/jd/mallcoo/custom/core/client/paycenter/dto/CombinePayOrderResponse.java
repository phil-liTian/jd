package com.jd.mallcoo.custom.core.client.paycenter.dto;

import lombok.Data;

import java.util.List;

/**
 * @author jiangzhiwei15
 */
public class CombinePayOrderResponse {
    /**
     * 支付单ID
     */
    private String payOrderId ;

    private List<SubPaymentOrderResponse> paymentOrderList;

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public List<SubPaymentOrderResponse> getPaymentOrderList() {
        return paymentOrderList;
    }

    public void setPaymentOrderList(List<SubPaymentOrderResponse> paymentOrderList) {
        this.paymentOrderList = paymentOrderList;
    }

    public static class SubPaymentOrderResponse {
        /**
         * 支付单ID
         */
        private String payOrderId;

        /**
         * 订单号
         */
        private String orderNo;

        public String getPayOrderId() {
            return payOrderId;
        }

        public void setPayOrderId(String payOrderId) {
            this.payOrderId = payOrderId;
        }

        public String getOrderNo() {
            return orderNo;
        }

        public void setOrderNo(String orderNo) {
            this.orderNo = orderNo;
        }
    }
}
