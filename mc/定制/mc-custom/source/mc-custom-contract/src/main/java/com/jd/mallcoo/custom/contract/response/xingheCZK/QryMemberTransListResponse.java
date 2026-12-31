package com.jd.mallcoo.custom.contract.response.xingheCZK;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class QryMemberTransListResponse {

    /**
     * 订单类型
     */
    @ApiModelProperty(value = "订单类型:1:消费记录; 2:购卡记录(充值和购卡); 3:转增记录(转增和领取); 4:退货记录; ")
    private Integer orderType;

    @ApiModelProperty(value = "商户号")
    private String issuerId;

    @ApiModelProperty(value = "门店号")
    private String merId;

    @ApiModelProperty(value = "门店名称")
    private String merName;

    @ApiModelProperty(value = "订单类型")
    private String type;

    @ApiModelProperty(value = "订单类型名称")
    private String typeName;

    /**
     * 订单交易时间，格式为yyyy-MM-dd HH:mm:ss
     */
    @ApiModelProperty(value = "订单交易时间")
    private String tranDate;

    @ApiModelProperty(value = "显示时间：格式为yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss",timezone = "GMT+8")
    private LocalDateTime showDate;

    @ApiModelProperty(value = "订单金额")
    private String orderAmount;

    @ApiModelProperty(value = "订单支付金额")
    private String payAmount;

    @ApiModelProperty(value = "退款金额")
    private String refundAmount;

    @ApiModelProperty(value = "转增金额")
    private String opeBalance;

    @ApiModelProperty(value = "订单号")
    private String orderId;

    @ApiModelProperty(value = "消费条码")
    private String tranId;

    @ApiModelProperty(value = "交易流水")
    private String txnId;

    @ApiModelProperty(value = "卡名称")
    private String cardName;

    @ApiModelProperty(value = "卡图标地址")
    private String cardPicUrl;

    @ApiModelProperty(value = "卡号")
    private String cardNo;
    /**
     * 赠送人名称
     */
    @ApiModelProperty(value = "赠送人名称")
    private String operName;

    /**
     * 接收人名称
     */
    @ApiModelProperty(value = "接收人名称")
    private String recName;


    public String getOperName() {
        return operName;
    }

    public void setOperName(String operName) {
        this.operName = operName;
    }

    public String getRecName() {
        return recName;
    }

    public void setRecName(String recName) {
        this.recName = recName;
    }

    public String getOpeBalance() {
        return opeBalance;
    }

    public void setOpeBalance(String opeBalance) {
        this.opeBalance = opeBalance;
    }

    public String getCardName() {
        return cardName;
    }

    public void setCardName(String cardName) {
        this.cardName = cardName;
    }

    public String getCardPicUrl() {
        return cardPicUrl;
    }

    public void setCardPicUrl(String cardPicUrl) {
        this.cardPicUrl = cardPicUrl;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public String getOrderAmount() {
        return orderAmount;
    }

    public void setOrderAmount(String orderAmount) {
        this.orderAmount = orderAmount;
    }

    public String getPayAmount() {
        return payAmount;
    }

    public void setPayAmount(String payAmount) {
        this.payAmount = payAmount;
    }

    public Integer getOrderType() {
        return orderType;
    }

    public void setOrderType(Integer orderType) {
        this.orderType = orderType;
    }

    public String getIssuerId() {
        return issuerId;
    }

    public void setIssuerId(String issuerId) {
        this.issuerId = issuerId;
    }

    public String getMerId() {
        return merId;
    }

    public void setMerId(String merId) {
        this.merId = merId;
    }

    public String getMerName() {
        return merName;
    }

    public void setMerName(String merName) {
        this.merName = merName;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getTypeName() {
        return typeName;
    }

    public void setTypeName(String typeName) {
        this.typeName = typeName;
    }

    public String getTranDate() {
        return tranDate;
    }

    public void setTranDate(String tranDate) {
        this.tranDate = tranDate;
    }

    public String getRefundAmount() {
        return refundAmount;
    }

    public void setRefundAmount(String refundAmount) {
        this.refundAmount = refundAmount;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getTxnId() {
        return txnId;
    }

    public void setTxnId(String txnId) {
        this.txnId = txnId;
    }

    public LocalDateTime getShowDate() {
        return showDate;
    }

    public void setShowDate(LocalDateTime showDate) {
        this.showDate = showDate;
    }

    public String getTranId() {
        return tranId;
    }

    public void setTranId(String tranId) {
        this.tranId = tranId;
    }
}
