package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;
import java.util.List;

@Data
@Schema(description = "订单详情传输对象")
public class OrderItemDto {

    @JsonProperty("Id")
    @Schema(description = "订单详情号")
    private String id;

    @JsonProperty("OrderId")
    @Schema(description = "支付单号")
    private String orderId;

    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private Integer orderStatus;

    @JsonProperty("RefundStatus")
    @Schema(description = "退款状态")
    private Integer refundStatus;

    @JsonProperty("CanRefund")
    @Schema(description = "可退款")
    private boolean canRefund;

    @JsonProperty("ExpireAutoRefund")
    @Schema(description = "过期是否自动退款")
    private boolean expireAutoRefund;

    @JsonProperty("RefundAvailable")
    @Schema(description = "退款可得\n可退款，但退款不可得的时候，申请退款按钮显示灰色\n退款不可得有以下可能\n1. 购买卡券已被核销\n2. 支付单超过退款最大时间")
    private boolean refundAvailable;

    @JsonProperty("InAvailableReason")
    @Schema(description = "退款不可得原因")
    private String inAvailableReason;

    @JsonProperty("RefundOrderId")
    @Schema(description = "退款单号")
    private String refundOrderId;

    @JsonProperty("Coupons")
    private List<CouponDetail> coupons;

    @JsonProperty("SequenceCode")
    private int sequenceCode;

    @JsonProperty("SequenceCodeText")
    private String sequenceCodeText;

    @JsonProperty("IsRefund")
    @Schema(description = "是否是退款")
    private boolean isRefund;

    @JsonProperty("IsCalculate")
    private boolean isCalculate;

    @JsonProperty("SequenceCodeScore")
    @Schema(description = "已退积分")
    private BigDecimal sequenceCodeScore = BigDecimal.ZERO;

    @JsonProperty("ScoreReturnStatus")
    @Schema(description = "积分退还状态")
    private Integer scoreReturnStatus = 0;

    @JsonProperty("SequenceRefundedCash")
    @Schema(description = "已退金额")
    private BigDecimal sequenceRefundedCash = BigDecimal.ZERO;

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

    public Integer getOrderStatus() {
        return orderStatus;
    }

    public void setOrderStatus(Integer orderStatus) {
        this.orderStatus = orderStatus;
    }

    public Integer getRefundStatus() {
        return refundStatus;
    }

    public void setRefundStatus(Integer refundStatus) {
        this.refundStatus = refundStatus;
    }

    public boolean getCanRefund() {
        return canRefund;
    }

    public void setCanRefund(boolean canRefund) {
        this.canRefund = canRefund;
    }

    public boolean getExpireAutoRefund() {
        return expireAutoRefund;
    }

    public void setExpireAutoRefund(boolean expireAutoRefund) {
        this.expireAutoRefund = expireAutoRefund;
    }

    public boolean getRefundAvailable() {
        return refundAvailable;
    }

    public void setRefundAvailable(boolean refundAvailable) {
        this.refundAvailable = refundAvailable;
    }

    public String getInAvailableReason() {
        return inAvailableReason;
    }

    public void setInAvailableReason(String inAvailableReason) {
        this.inAvailableReason = inAvailableReason;
    }

    public String getRefundOrderId() {
        return refundOrderId;
    }

    public void setRefundOrderId(String refundOrderId) {
        this.refundOrderId = refundOrderId;
    }

    public List<CouponDetail> getCoupons() {
        return coupons;
    }

    public void setCoupons(List<CouponDetail> coupons) {
        this.coupons = coupons;
    }

    public int getSequenceCode() {
        return sequenceCode;
    }

    public void setSequenceCode(int sequenceCode) {
        this.sequenceCode = sequenceCode;
    }

    public String getSequenceCodeText() {
        return sequenceCodeText;
    }

    public void setSequenceCodeText(String sequenceCodeText) {
        this.sequenceCodeText = sequenceCodeText;
    }

    public boolean getIsRefund() {
        return isRefund;
    }

    public void setIsRefund(boolean isRefund) {
        this.isRefund = isRefund;
    }

    public boolean getIsCalculate() {
        return isCalculate;
    }

    public void setIsCalculate(boolean isCalculate) {
        this.isCalculate = isCalculate;
    }

    public BigDecimal getSequenceCodeScore() {
        return sequenceCodeScore;
    }

    public void setSequenceCodeScore(BigDecimal sequenceCodeScore) {
        this.sequenceCodeScore = sequenceCodeScore;
    }

    public Integer getScoreReturnStatus() {
        return scoreReturnStatus;
    }

    public void setScoreReturnStatus(Integer scoreReturnStatus) {
        this.scoreReturnStatus = scoreReturnStatus;
    }

    public BigDecimal getSequenceRefundedCash() {
        return sequenceRefundedCash;
    }

    public void setSequenceRefundedCash(BigDecimal sequenceRefundedCash) {
        this.sequenceRefundedCash = sequenceRefundedCash;
    }
}
