package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class RefundOrderDto {
    /**
     * 退款单传输对象
     * /
     */
    @Schema(description = "退款单号")
    @JsonProperty("Id")
    private String id;
    /**
     * 退款现金
     */
    @Schema(description = "退款现金")
    @JsonProperty("Cash")
    private BigDecimal cash;
    /**
     * 退还积分
     */
    @Schema(description = "退还积分")
    @JsonProperty("Score")
    private BigDecimal score;
    /**
     * 申请退款时间戳
     */
    @Schema(description = "申请退款时间戳")
    @JsonProperty("ApplyTimestamp")
    private Long applyTimestamp;
    /**
     * 退款审核时间戳
     */
    @Schema(description = "退款审核时间戳")
    @JsonProperty("AuditTimestamp")
    private Long auditTimestamp;
    /**
     * 退款时间戳
     */
    @Schema(description = "退款时间戳")
    @JsonProperty("RefundTimestamp")
    private Long refundTimestamp;
    /**
     * 用户撤销时间戳
     */
    @Schema(description = "用户撤销时间戳")
    @JsonProperty("UserCancelTimestamp")
    private Long userCancelTimestamp;
    /**
     * 退款状态
     */
    @Schema(description = "退款状态")
    @JsonProperty("RefundStatus")
    private Integer refundStatus;
    /**
     * 退款理由
     */
    @Schema(description = "退款理由")
    @JsonProperty("RefundReason")
    private String refundReason;
    /**
     * 退款流程
     */
    @Schema(description = "退款流程")
    @JsonProperty("RefundFlow")
    private Integer refundFlow;
    /**
     * 退款渠道
     */
    @Schema(description = "退款渠道")
    @JsonProperty("Channel")
    private Integer channel;
    /**
     * 手动退款渠道
     */
    @Schema(description = "手动退款渠道")
    @JsonProperty("ManualRefundChannel")
    private String manualRefundChannel;
    /**
     * 手动退款时间戳
     */
    @Schema(description = "手动退款时间戳")
    @JsonProperty("ManualRefundTimestamp")
    private Long manualRefundTimestamp;
}
