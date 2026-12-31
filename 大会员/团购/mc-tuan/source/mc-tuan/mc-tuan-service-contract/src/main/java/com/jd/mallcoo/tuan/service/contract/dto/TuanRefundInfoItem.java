package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 退款实体
 */
@Data
public class TuanRefundInfoItem {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 退款单号
     */
    @JsonProperty("RefundOrderNo")
    @Schema(description = "退款单号")
    private String refundOrderNo;

    /**
     * 退款时间
     */
    @JsonProperty("RefundTime")
    @Schema(description = "退款时间")
    private String refundTime;

    /**
     * 订单编号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单编号")
    private String orderNo;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private String payTime;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    @Schema(description = "团购类型")
    private Integer tuanType;

    /**
     * 团购ID
     */
    @JsonProperty("TuanID")
    @Schema(description = "团购ID")
    private Long tuanID;

    /**
     * 团购名称
     */
    @JsonProperty("TuanName")
    @Schema(description = "团购名称")
    private String tuanName;

    /**
     * 退款金额
     */
    @JsonProperty("Amount")
    @Schema(description = "退款金额")
    private BigDecimal amount;

    /**
     * 退还积分
     */
    @JsonProperty("Score")
    @Schema(description = "退还积分")
    private BigDecimal score;

    /**
     * 退货数量
     */
    @JsonProperty("Quantity")
    @Schema(description = "退货数量")
    private Integer quantity;

    /**
     * 剩余可退数量
     */
    @JsonProperty("CanRefundQuantity")
    @Schema(description = "剩余可退数量")
    private Integer canRefundQuantity;
}
