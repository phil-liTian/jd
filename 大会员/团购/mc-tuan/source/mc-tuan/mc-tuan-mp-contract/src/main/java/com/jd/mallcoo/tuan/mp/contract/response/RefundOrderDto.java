package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Schema(description = "退款单DTO")
public class RefundOrderDto {

    @Schema(description = "主键")
    @JsonProperty("ID")
    private String id;

    @Schema(description = "订单号(支付单号)")
    @JsonProperty("OrderId")
    private String orderId;

    @Schema(description = "第三方支付单号")
    @JsonProperty("OrderPayNumber")
    private String orderPayNumber;

    @Schema(description = "支付渠道")
    @JsonProperty("PayChannel")
    private int payChannel;

    @Schema(description = "第三方退款单号/支付中心退款单号")
    @JsonProperty("RefundNumber")
    private String refundNumber;

    @Schema(description = "退款现金")
    @JsonProperty("Cash")
    private BigDecimal cash;

    @Schema(description = "退回积分")
    @JsonProperty("Score")
    private BigDecimal score;

    @Schema(description = "退款类型")
    @JsonProperty("RefundType")
    private Integer refundType;

    @Schema(description = "商场Id")
    @JsonProperty("MallId")
    private long mallId;

    @Schema(description = "买家Id")
    @JsonProperty("UserId")
    private long userId;

    @Schema(description = "买家名")
    @JsonProperty("UserName")
    private String userName;

    @Schema(description = "买家手机")
    @JsonProperty("UserMobile")
    private String userMobile;

    @Schema(description = "买家昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "团购名字")
    @JsonProperty("TuanName")
    private String tuanName;

    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    @Schema(description = "退款目标")
    @JsonProperty("RefundTarget")
    private Integer refundTarget;

    @Schema(description = "订单退款状态")
    @JsonProperty("RefundStatus")
    private Integer refundStatus;

    @Schema(description = "订单内部退款状态")
    @JsonProperty("InternalRefundStatus")
    private Integer internalRefundStatus;

    @Schema(description = "资金退款状态")
    @JsonProperty("CashRefundStatus")
    private Integer cashRefundStatus;

    @Schema(description = "积分退还状态")
    @JsonProperty("ScoreRefundStatus")
    private Integer scoreRefundStatus;

    @Schema(description = "审核用户")
    @JsonProperty("AuditUser")
    private String auditUser;

    @Schema(description = "审核备注")
    @JsonProperty("AuditRemark")
    private String auditRemark;

    @Schema(description = "审核时间/退款提交时间")
    @JsonProperty("AuditTime")
    private LocalDateTime auditTime;

    @Schema(description = "创建时间")
    @JsonProperty("CreateTime")
    private LocalDateTime createTime;

    @Schema(description = "退款原因")
    @JsonProperty("RefundReason")
    private String refundReason;

    @Schema(description = "退款时间")
    @JsonProperty("RefundTime")
    private LocalDateTime refundTime;

    @Schema(description = "申请时间")
    @JsonProperty("ApplyTime")
    private LocalDateTime applyTime;

    @Schema(description = "用户取消时间")
    @JsonProperty("UserCancelTime")
    private LocalDateTime userCancelTime;

    @Schema(description = "退款流程")
    @JsonProperty("RefundFlow")
    private Integer refundFlow;

    @Schema(description = "手动退款时间")
    @JsonProperty("ManualRefundTime")
    private LocalDateTime manualRefundTime;

    @Schema(description = "退款备注")
    @JsonProperty("RefundRemark")
    private String refundRemark;

    @Schema(description = "手动退款渠道")
    @JsonProperty("ManualRefundChannel")
    private String manualRefundChannel;

    @Schema(description = "审核用户Id")
    @JsonProperty("AuditUserId")
    private long auditUserId;

    @Schema(description = "版本号")
    @JsonProperty("Version")
    private int version;

    public void populateOrderInfo(OrderDto order) {
        if (order == null)
            return;
        this.orderId = order.getId();
        this.payChannel = order.getPayChannel();
        this.orderPayNumber = order.getPayNumber();
        this.mallId = order.getMallId();
        this.userId = order.getUserId();
        this.userName = order.getUserName();
        this.nickName = order.getNickName();
        this.userMobile = order.getUserMobile();
        this.tuanId = order.getTuanId();
        this.tuanName = order.getTuanName();
        this.tuanType = order.getTuanType();
    }

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getOrderId() {
        return orderId;
    }

    public void setOrderId(String orderId) {
        this.orderId = orderId;
    }

    public String getOrderPayNumber() {
        return orderPayNumber;
    }

    public void setOrderPayNumber(String orderPayNumber) {
        this.orderPayNumber = orderPayNumber;
    }

    public int getPayChannel() {
        return payChannel;
    }

    public void setPayChannel(int payChannel) {
        this.payChannel = payChannel;
    }

    public String getRefundNumber() {
        return refundNumber;
    }

    public void setRefundNumber(String refundNumber) {
        this.refundNumber = refundNumber;
    }

    public BigDecimal getCash() {
        return cash;
    }

    public void setCash(BigDecimal cash) {
        this.cash = cash;
    }

    public BigDecimal getScore() {
        return score;
    }

    public void setScore(BigDecimal score) {
        this.score = score;
    }

    public Integer getRefundType() {
        return refundType;
    }

    public void setRefundType(Integer refundType) {
        this.refundType = refundType;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public long getTuanId() {
        return tuanId;
    }

    public void setTuanId(long tuanId) {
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

    public Integer getRefundTarget() {
        return refundTarget;
    }

    public void setRefundTarget(Integer refundTarget) {
        this.refundTarget = refundTarget;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        this.refundStatus = refundStatus;
    }

    public Integer getInternalRefundStatus() {
        return internalRefundStatus;
    }

    public void setInternalRefundStatus(Integer internalRefundStatus) {
        this.internalRefundStatus = internalRefundStatus;
    }

    public Integer getCashRefundStatus() {
        return cashRefundStatus;
    }

    public void setCashRefundStatus(Integer cashRefundStatus) {
        this.cashRefundStatus = cashRefundStatus;
    }

    public Integer getScoreRefundStatus() {
        return scoreRefundStatus;
    }

    public void setScoreRefundStatus(Integer scoreRefundStatus) {
        this.scoreRefundStatus = scoreRefundStatus;
    }

    public String getAuditUser() {
        return auditUser;
    }

    public void setAuditUser(String auditUser) {
        this.auditUser = auditUser;
    }

    public String getAuditRemark() {
        return auditRemark;
    }

    public void setAuditRemark(String auditRemark) {
        this.auditRemark = auditRemark;
    }

    public LocalDateTime getAuditTime() {
        return auditTime;
    }

    public void setAuditTime(LocalDateTime auditTime) {
        this.auditTime = auditTime;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
    }

    public String getRefundReason() {
        return refundReason;
    }

    public void setRefundReason(String refundReason) {
        this.refundReason = refundReason;
    }

    public LocalDateTime getRefundTime() {
        return refundTime;
    }

    public void setRefundTime(LocalDateTime refundTime) {
        this.refundTime = refundTime;
    }

    public LocalDateTime getApplyTime() {
        return applyTime;
    }

    public void setApplyTime(LocalDateTime applyTime) {
        this.applyTime = applyTime;
    }

    public LocalDateTime getUserCancelTime() {
        return userCancelTime;
    }

    public void setUserCancelTime(LocalDateTime userCancelTime) {
        this.userCancelTime = userCancelTime;
    }

    public Integer getRefundFlow() {
        return refundFlow;
    }

    public void setRefundFlow(Integer refundFlow) {
        this.refundFlow = refundFlow;
    }

    public LocalDateTime getManualRefundTime() {
        return manualRefundTime;
    }

    public void setManualRefundTime(LocalDateTime manualRefundTime) {
        this.manualRefundTime = manualRefundTime;
    }

    public String getRefundRemark() {
        return refundRemark;
    }

    public void setRefundRemark(String refundRemark) {
        this.refundRemark = refundRemark;
    }

    public String getManualRefundChannel() {
        return manualRefundChannel;
    }

    public void setManualRefundChannel(String manualRefundChannel) {
        this.manualRefundChannel = manualRefundChannel;
    }

    public long getAuditUserId() {
        return auditUserId;
    }

    public void setAuditUserId(long auditUserId) {
        this.auditUserId = auditUserId;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}