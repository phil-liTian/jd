package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

public class OrderViewModel extends OrderDto {
    @JsonProperty("BuyerMessage")
    @Schema(description = "买家留言")
    private String buyerMessage;

    @JsonProperty("TuanCategoryName")
    @Schema(description = "团购分类")
    private String tuanCategoryName;

    @JsonProperty("PayOrderId")
    @Schema(description = "支付单ID")
    private String payOrderId;

    @JsonProperty("OrderItemId")
    @Schema(description = "子订单编号")
    private String orderItemId;

    @JsonProperty("OrderPayNumber")
    @Schema(description = "支付流水号")
    private String orderPayNumber;

    @JsonProperty("TotalAmount")
    @Schema(description = "小计")
    private BigDecimal totalAmount;

    @JsonProperty("GroupDiscount")
    @Schema(description = "拼单优惠")
    private String groupDiscount;

    @JsonProperty("GroupStatusDesc")
    @Schema(description = "拼单状态描述")
    private String groupStatusDesc;

    @JsonProperty("ScoreStatusDesc")
    @Schema(description = "扣积分状态描述")
    private String scoreStatusDesc;

    @JsonProperty("OrderStatusDesc")
    @Schema(description = "订单状态描述")
    private String orderStatusDesc;

    @JsonProperty("IsGroupMaster")
    @Schema(description = "是否拼主")
    private boolean isGroupMaster;

    @JsonProperty("RefundDesc")
    @Schema(description = "是否有退款")
    private String refundDesc;

    @JsonProperty("RefundStatus")
    @Schema(description = "订单退款状态")
    private Integer refundStatus;

    @JsonProperty("RefundStatusDesc")
    @Schema(description = "退款状态")
    private String refundStatusDesc;

    @JsonProperty("RefundCash")
    @Schema(description = "退款现金【需求R2024080101579按子订单】")
    private BigDecimal refundCash;

    @JsonProperty("ReturnScore")
    @Schema(description = "退回积分【需求R2024080101579按子订单】")
    private BigDecimal returnScore;

    @JsonProperty("ItemCash")
    @Schema(description = "订单详情现金")
    private BigDecimal itemCash;

    @JsonProperty("ItemScore")
    @Schema(description = "订单详情积分")
    private BigDecimal itemScore;

    @JsonProperty("SendCouponStatusDesc")
    @Schema(description = "发券状态描述")
    private String sendCouponStatusDesc;

    @JsonProperty("SendCouponDesc")
    @Schema(description = "发券描述")
    private String sendCouponDesc;

    @JsonProperty("MemberLevelDiscount")
    @Schema(description = "会员等级优惠")
    private String memberLevelDiscount;

    @JsonProperty("ChannelDesc")
    @Schema(description = "支付渠道描述")
    private String channelDesc;

    @JsonProperty("ShareStatusDesc")
    @Schema(description = "分账状态描述")
    private String shareStatusDesc;

    public String getBuyerMessage() {
        return buyerMessage;
    }

    public void setBuyerMessage(String buyerMessage) {
        this.buyerMessage = buyerMessage;
    }

    public String getTuanCategoryName() {
        return tuanCategoryName;
    }

    public void setTuanCategoryName(String tuanCategoryName) {
        this.tuanCategoryName = tuanCategoryName;
    }

    public String getPayOrderId() {
        return payOrderId;
    }

    public void setPayOrderId(String payOrderId) {
        this.payOrderId = payOrderId;
    }

    public String getOrderItemId() {
        return orderItemId;
    }

    public void setOrderItemId(String orderItemId) {
        this.orderItemId = orderItemId;
    }

    public String getOrderPayNumber() {
        return orderPayNumber;
    }

    public void setOrderPayNumber(String orderPayNumber) {
        this.orderPayNumber = orderPayNumber;
    }

    public BigDecimal getTotalAmount() {
        return totalAmount;
    }

    public void setTotalAmount(BigDecimal totalAmount) {
        this.totalAmount = totalAmount;
    }

    public String getGroupDiscount() {
        return groupDiscount;
    }

    public void setGroupDiscount(String groupDiscount) {
        this.groupDiscount = groupDiscount;
    }

    public String getGroupStatusDesc() {
        return groupStatusDesc;
    }

    public void setGroupStatusDesc(String groupStatusDesc) {
        this.groupStatusDesc = groupStatusDesc;
    }

    public String getScoreStatusDesc() {
        return scoreStatusDesc;
    }

    public void setScoreStatusDesc(String scoreStatusDesc) {
        this.scoreStatusDesc = scoreStatusDesc;
    }

    public String getOrderStatusDesc() {
        return orderStatusDesc;
    }

    public void setOrderStatusDesc(String orderStatusDesc) {
        this.orderStatusDesc = orderStatusDesc;
    }

    public boolean getIsGroupMaster() {
        return isGroupMaster;
    }

    public void setIsGroupMaster(boolean isGroupMaster) {
        this.isGroupMaster = isGroupMaster;
    }

    public String getRefundDesc() {
        return refundDesc;
    }

    public void setRefundDesc(String refundDesc) {
        this.refundDesc = refundDesc;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        this.refundStatus = refundStatus;
    }

    public String getRefundStatusDesc() {
        return refundStatusDesc;
    }

    public void setRefundStatusDesc(String refundStatusDesc) {
        this.refundStatusDesc = refundStatusDesc;
    }

    public BigDecimal getRefundCash() {
        return refundCash;
    }

    public void setRefundCash(BigDecimal refundCash) {
        this.refundCash = refundCash;
    }

    public BigDecimal getReturnScore() {
        return returnScore;
    }

    public void setReturnScore(BigDecimal returnScore) {
        this.returnScore = returnScore;
    }

    public BigDecimal getItemCash() {
        return itemCash;
    }

    public void setItemCash(BigDecimal itemCash) {
        this.itemCash = itemCash;
    }

    public BigDecimal getItemScore() {
        return itemScore;
    }

    public void setItemScore(BigDecimal itemScore) {
        this.itemScore = itemScore;
    }

    public String getSendCouponStatusDesc() {
        return sendCouponStatusDesc;
    }

    public void setSendCouponStatusDesc(String sendCouponStatusDesc) {
        this.sendCouponStatusDesc = sendCouponStatusDesc;
    }

    public String getSendCouponDesc() {
        return sendCouponDesc;
    }

    public void setSendCouponDesc(String sendCouponDesc) {
        this.sendCouponDesc = sendCouponDesc;
    }

    public String getMemberLevelDiscount() {
        return memberLevelDiscount;
    }

    public void setMemberLevelDiscount(String memberLevelDiscount) {
        this.memberLevelDiscount = memberLevelDiscount;
    }

    public String getChannelDesc() {
        return channelDesc;
    }

    public void setChannelDesc(String channelDesc) {
        this.channelDesc = channelDesc;
    }

    public String getShareStatusDesc() {
        return shareStatusDesc;
    }

    public void setShareStatusDesc(String shareStatusDesc) {
        this.shareStatusDesc = shareStatusDesc;
    }
}