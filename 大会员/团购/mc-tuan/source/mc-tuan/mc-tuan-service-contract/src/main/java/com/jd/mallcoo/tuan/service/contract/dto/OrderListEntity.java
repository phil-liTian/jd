package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class OrderListEntity {

    /**
     * 订单号（支付单号）
     */
    @JsonProperty("Id")
    @Schema(description = "订单号（支付单号）")
    private String id;

    /**
     * 团购ID
     */
    @JsonProperty("TuanId")
    @Schema(description = "团购ID")
    private Long tuanId;

    /**
     * 团购版本
     */
    @JsonProperty("TuanVersion")
    @Schema(description = "团购版本")
    private Integer tuanVersion;

    /**
     * 团购大图
     */
    @JsonProperty("TuanBigImage")
    @Schema(description = "团购大图")
    private String tuanBigImage;

    /**
     * 团购小图
     */
    @JsonProperty("TuanSmallImage")
    @Schema(description = "团购小图")
    private String tuanSmallImage;

    /**
     * 团购名称
     */
    @JsonProperty("TuanName")
    @Schema(description = "团购名称")
    private String tuanName;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    @Schema(description = "团购类型")
    private Integer tuanType;

    /**
     * 团购限购数量
     */
    @JsonProperty("TuanBuyLimit")
    @Schema(description = "团购限购数量")
    private Integer tuanBuyLimit;

    /**
     * 市场价
     */
    @JsonProperty("MarketPrice")
    @Schema(description = "市场价")
    private BigDecimal marketPrice;

    /**
     * 团购价
     */
    @JsonProperty("TuanPrice")
    @Schema(description = "团购价")
    private BigDecimal tuanPrice;

    /**
     * 购买数量
     */
    @JsonProperty("Count")
    @Schema(description = "购买数量")
    private Integer count;

    /**
     * 总价
     */
    @JsonProperty("TotalPrice")
    @Schema(description = "总价")
    private BigDecimal totalPrice;

    /**
     * 支付现金
     */
    @JsonProperty("PayCash")
    @Schema(description = "支付现金")
    private BigDecimal payCash;

    /**
     * 订单状态
     */
    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private Integer orderStatus;

    /**
     * 现金支付状态
     */
    @JsonProperty("CashPayStatus")
    @Schema(description = "现金支付状态")
    private Integer cashPayStatus;

    /**
     * 创建时间戳
     */
    @JsonProperty("CreateTimestamp")
    @Schema(description = "创建时间戳")
    private Long createTimestamp;

    /**
     * 过期时间戳
     */
    @JsonProperty("ExpireTimestamp")
    @Schema(description = "过期时间戳")
    private Long expireTimestamp;

    /**
     * 支付时间戳
     */
    @JsonProperty("PayTimestamp")
    @Schema(description = "支付时间戳")
    private Long payTimestamp;

    /**
     * 支付单已创建
     */
    @JsonProperty("PayOrderCreated")
    @Schema(description = "支付单已创建")
    private Boolean payOrderCreated;

    /**
     * 买家留言标题
     */
    @JsonProperty("BuyerMsgTitle")
    @Schema(description = "买家留言标题")
    private String buyerMsgTitle;

    /**
     * 买家留言
     */
    @JsonProperty("BuyerMsg")
    @Schema(description = "买家留言")
    private String buyerMsg;

    /**
     * 积分抵扣金额
     */
    @JsonProperty("ScorePrice")
    @Schema(description = "积分抵扣金额")
    private BigDecimal scorePrice;

    /**
     * 使用的积分
     */
    @JsonProperty("UsedScore")
    @Schema(description = "使用的积分")
    private BigDecimal usedScore;
}
