package com.jd.mallcoo.invitelease.service.contract.request;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.invitelease.common.utils.MultiFormatLocalDateTimeDeserializer;

import java.math.BigDecimal;
import java.time.LocalDateTime;

/**
 * 支付中心支付通知请求
 */
public class AppPayNotify {

    /**
     * 支付单号
     */
    @JsonProperty("PayOrderId")
    private String payOrderId;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    private String orderNo;

    /**
     * 支付金额
     */
    @JsonProperty("Amount")
    private BigDecimal amount;

    /**
     * 支付时间
     */
    @JsonProperty("PaymentTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime paymentTime;


    //
    // 摘要:
    //     支付渠道 1微信公众号支付 2支付宝收银台支付 3微信APP支付 4支付宝APP支付
    @JsonProperty("PayChannel")
    private int payChannel;

    /**
     * 交易流水号
     */
    @JsonProperty("TransactionId")
    private String transactionId;

    /**
     * 支付状态
     */
    @JsonProperty("PayStatus")
    private Integer payStatus;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    private Long userId;

    /**
     * 扩展参数
     */
    @JsonProperty("ExtParams")
    private String extParams;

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

    public BigDecimal getAmount() {
        return amount;
    }

    public void setAmount(BigDecimal amount) {
        this.amount = amount;
    }

    public LocalDateTime getPaymentTime() {
        return paymentTime;
    }

    public void setPaymentTime(LocalDateTime paymentTime) {
        this.paymentTime = paymentTime;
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

    public Integer getPayStatus() {
        return payStatus;
    }

    public void setPayStatus(Integer payStatus) {
        this.payStatus = payStatus;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getExtParams() {
        return extParams;
    }

    public void setExtParams(String extParams) {
        this.extParams = extParams;
    }
}
