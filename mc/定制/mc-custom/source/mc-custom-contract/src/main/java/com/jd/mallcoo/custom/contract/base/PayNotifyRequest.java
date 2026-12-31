package com.jd.mallcoo.custom.contract.base;

import com.fasterxml.jackson.annotation.JsonFormat;

import java.util.List;

public class PayNotifyRequest {
    private List<OrderPayNotify> orderPayNotify;
    private String PayOrderId;
    private String OrderNo;
    private String PaymentTime;
    private Double Amount;
    private Integer PayChannel;
    private String TransactionId;
    private String Buyer;

    public List<OrderPayNotify> getOrderPayNotify() {
        return orderPayNotify;
    }

    public void setOrderPayNotify(List<OrderPayNotify> orderPayNotify) {
        this.orderPayNotify = orderPayNotify;
    }

    public String getPayOrderId() {
        return PayOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        PayOrderId = payOrderId;
    }

    public String getOrderNo() {
        return OrderNo;
    }

    public void setOrderNo(String orderNo) {
        OrderNo = orderNo;
    }

    public String getPaymentTime() {
        return PaymentTime;
    }

    public void setPaymentTime(String paymentTime) {
        PaymentTime = paymentTime;
    }

    public Double getAmount() {
        return Amount;
    }

    public void setAmount(Double amount) {
        Amount = amount;
    }

    public Integer getPayChannel() {
        return PayChannel;
    }

    public void setPayChannel(Integer payChannel) {
        PayChannel = payChannel;
    }

    public String getTransactionId() {
        return TransactionId;
    }

    public void setTransactionId(String transactionId) {
        TransactionId = transactionId;
    }

    public String getBuyer() {
        return Buyer;
    }

    public void setBuyer(String buyer) {
        Buyer = buyer;
    }



    public static class OrderPayNotify {
        private String PayOrderId;
        private String OrderNo;
        private Double Amount;
        private Integer PayChannel;
        private String TransactionId;

        public String getPayOrderId() {
            return PayOrderId;
        }

        public void setPayOrderId(String payOrderId) {
            PayOrderId = payOrderId;
        }

        public String getOrderNo() {
            return OrderNo;
        }

        public void setOrderNo(String orderNo) {
            OrderNo = orderNo;
        }

        public Double getAmount() {
            return Amount;
        }

        public void setAmount(Double amount) {
            Amount = amount;
        }

        public Integer getPayChannel() {
            return PayChannel;
        }

        public void setPayChannel(Integer payChannel) {
            PayChannel = payChannel;
        }

        public String getTransactionId() {
            return TransactionId;
        }

        public void setTransactionId(String transactionId) {
            TransactionId = transactionId;
        }
    }
}
