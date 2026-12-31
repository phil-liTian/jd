package com.jd.mallcoo.custom.contract.dto.yidigang;

import java.math.BigDecimal;
import java.time.LocalDateTime;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

public class payOrderNotifyRequest {

    /**
     * 支付单号
     */
    @JsonProperty("PayOrderId")
    private String payOrderId;

    /**
     * 支付单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 支付时间
     */
    @JsonProperty("PaymentTime")
    private String paymentTime;

    /**
     * 支付金额
     */
    @JsonProperty("Amount")
    private BigDecimal amount;

    /**
     * 支付渠道 1微信公众号支付 2支付宝收银台支付 3微信APP支付 4支付宝APP支付
     */
    @JsonProperty("PayChannel")
    private int payChannel;

    /**
     * 第三方支付单号
     */
    @JsonProperty("TransactionId")
    private String transactionId;

    /**
     * 购买者用户ID（第三方）
     */
    @JsonProperty("Buyer")
    private String buyer;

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

    public String getPaymentTime() {
        return paymentTime;
    }

    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    public void setPaymentTime(String paymentTime) {
        this.paymentTime = paymentTime;
    }

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public int getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(int payChannel) {
        this.payChannel = payChannel;
    }

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public String getBuyer() {
        return buyer;
    }

    public void setBuyer(String buyer) {
        this.buyer = buyer;
    }
}
