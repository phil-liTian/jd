package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.request.xingheCZK.CardExtInfoModel;
import io.swagger.annotations.ApiModelProperty;

import java.math.BigDecimal;
import java.time.LocalDateTime;
import java.util.List;

public class GetPayOrderInfoResponse {

    @ApiModelProperty(value = "支付单ID", name = "PayOrderId")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    @ApiModelProperty(value = "订单号", name = "OrderNo")
    @JsonProperty("OrderNo")
    private String orderNo;

    @ApiModelProperty(value = "金额", name = "Amount")
    @JsonProperty("Amount")
    private BigDecimal amount;

    @ApiModelProperty(value = "支付状态", name = "State")
    @JsonProperty("State")
    private int state;

    @ApiModelProperty(value = "订单类型", name = "OrderType")
    @JsonProperty("OrderType")
    private String orderType;

    @ApiModelProperty(value = "订单标题", name = "OrderTitle")
    @JsonProperty("OrderTitle")
    private String orderTitle;

    @ApiModelProperty(value = "第三方支付单号", name = "TransactionId")
    @JsonProperty("TransactionId")
    private String transactionId;

    @ApiModelProperty(value = "支付渠道", name = "PayChannel")
    @JsonProperty("PayChannel")
    private String payChannel;

    @ApiModelProperty(value = "过期时间秒数", name = "ExpireSeconds")
    @JsonProperty("ExpireSeconds")
    private int expireSeconds;

    @ApiModelProperty(value = "支付时间", name = "PaymentTime")
    @JsonProperty("PaymentTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime paymentTime;

    @ApiModelProperty(value = "支付成功后跳转的页面", name = "ReturnUrl")
    @JsonProperty("ReturnUrl")
    private String returnUrl;

    @ApiModelProperty(value = "订单所属用户ID", name = "UserId")
    @JsonProperty("UserId")
    private long userId;

    @ApiModelProperty(value = "系统时间", name = "ServiceTime")
    @JsonProperty("ServiceTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime serviceTime;

    @ApiModelProperty(value = "过期时间", name = "ExpireTime")
    @JsonProperty("ExpireTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    private LocalDateTime expireTime;

    @ApiModelProperty(value = "卡信息列表", name = "CardExtInfo")
    @JsonProperty("CardExtInfo")
    private List<CardExtInfoModel> cardExtInfo;

    @ApiModelProperty(value = "总金额", name = "TotalAmount")
    @JsonProperty("TotalAmount")
    private String totalAmount;

    // getters and setters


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

    public int getState() {
        return state;
    }

    public void setState(int state) {
        this.state = state;
    }

    public String getOrderType() {
        return orderType;
    }

    public void setOrderType(String orderType) {
        this.orderType = orderType;
    }

    public String getOrderTitle() {
        return orderTitle;
    }

    public void setOrderTitle(String orderTitle) {
        this.orderTitle = orderTitle;
    }

    public String getTransactionId() {
        return transactionId;
    }

    public void setTransactionId(String transactionId) {
        this.transactionId = transactionId;
    }

    public String getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(String payChannel) {
        this.payChannel = payChannel;
    }

    public int getExpireSeconds() {
        return expireSeconds;
    }

    public void setExpireSeconds(int expireSeconds) {
        this.expireSeconds = expireSeconds;
    }

    public LocalDateTime getPaymentTime() {
        return paymentTime;
    }

    public void setPaymentTime(LocalDateTime paymentTime) {
        this.paymentTime = paymentTime;
    }

    public String getReturnUrl() {
        return returnUrl;
    }

    public void setReturnUrl(String returnUrl) {
        this.returnUrl = returnUrl;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public LocalDateTime getServiceTime() {
        return serviceTime;
    }

    public void setServiceTime(LocalDateTime serviceTime) {
        this.serviceTime = serviceTime;
    }

    public LocalDateTime getExpireTime() {
        return expireTime;
    }

    public void setExpireTime(LocalDateTime expireTime) {
        this.expireTime = expireTime;
    }

    public List<CardExtInfoModel> getCardExtInfo() {
        return cardExtInfo;
    }

    public void setCardExtInfo(List<CardExtInfoModel> cardExtInfo) {
        this.cardExtInfo = cardExtInfo;
    }

    public String getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(String totalAmount) {
        this.totalAmount = totalAmount;
    }
}
