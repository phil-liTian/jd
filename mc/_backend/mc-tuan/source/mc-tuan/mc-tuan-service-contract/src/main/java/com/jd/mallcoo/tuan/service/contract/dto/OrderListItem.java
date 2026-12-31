package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

@Data
public class OrderListItem {

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 团购ID
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购ID")
    private Long tuanId;

    /**
     * 团购名称
     */
    @JsonProperty("TuanName")
    @Schema(description = "团购名称")
    private String tuanName;

    /**
     * 订单号
     */
    @JsonProperty("OrderID")
    @Schema(description = "订单号")
    private String orderID;

    /**
     * 子订单编号
     */
    @JsonProperty("ItemNo")
    @Schema(description = "子订单编号")
    private String itemNo;

    /**
     * 支付时间
     */
    @JsonProperty("PayTime")
    @Schema(description = "支付时间")
    private LocalDateTime payTime;

    /**
     * 购买数量
     */
    @JsonProperty("BuyQuantity")
    @Schema(description = "购买数量")
    private Integer buyQuantity;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 用户名
     */
    @JsonProperty("UserName")
    @Schema(description = "用户名")
    private String userName;

    /**
     * 支付金额
     */
    @JsonProperty("PayAmount")
    @Schema(description = "支付金额")
    private Double payAmount;

    /**
     * 支付积分
     */
    @JsonProperty("PayBonus")
    @Schema(description = "支付积分")
    private Double payBonus;

    /**
     * 支付状态
     */
    @JsonProperty("PayStatus")
    @Schema(description = "支付状态")
    private Integer payStatus;

    /**
     * 是否有退款
     */
    @JsonProperty("HasRefund")
    @Schema(description = "是否有退款")
    private Boolean hasRefund;

    /**
     * 退款单编号
     */
    @JsonProperty("RefundOrderId")
    @Schema(description = "退款单编号")
    private String refundOrderId;

    /**
     * 退款金额
     */
    @JsonProperty("RefundAmount")
    @Schema(description = "退款金额")
    private Double refundAmount;

    /**
     * 退还积分
     */
    @JsonProperty("RefundBouns")
    @Schema(description = "退还积分")
    private Double refundBouns;

    /**
     * 退款时间
     */
    @JsonProperty("RefundTime")
    @Schema(description = "退款时间")
    private String refundTime;
}
