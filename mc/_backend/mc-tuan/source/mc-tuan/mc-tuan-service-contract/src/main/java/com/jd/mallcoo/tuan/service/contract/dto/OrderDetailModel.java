package com.jd.mallcoo.tuan.service.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 订单详情实体
 */
@Data
public class OrderDetailModel {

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
     * 订单名称
     */
    @JsonProperty("OrderName")
    @Schema(description = "订单名称")
    private String orderName;

    /**
     * 订单实付金额
     */
    @JsonProperty("PayCash")
    @Schema(description = "订单实付金额")
    private BigDecimal payCash;

    /**
     * 抵扣积分
     */
    @JsonProperty("UsedScore")
    @Schema(description = "抵扣积分")
    private BigDecimal usedScore;

    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private Long mallId;

    /**
     * 买家Id
     */
    @JsonProperty("UserId")
    @Schema(description = "买家Id")
    private Long userId;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 买家手机
     */
    @JsonProperty("UserMobile")
    @Schema(description = "买家手机")
    private String userMobile;

    /**
     * 创建时间戳
     */
    @JsonProperty("CreateTimestamp")
    @Schema(description = "创建时间戳")
    private Long createTimestamp;

    /**
     * 支付时间戳
     */
    @JsonProperty("PayTimestamp")
    @Schema(description = "支付时间戳")
    private Long payTimestamp;

    /**
     * 支付渠道
     */
    @JsonProperty("PayChannel")
    @Schema(description = "支付渠道")
    private Integer payChannel;

    /**
     * 现金支付状态
     */
    @JsonProperty("CashPayStatus")
    @Schema(description = "现金支付状态")
    private Integer cashPayStatus;

    /**
     * 订单状态
     */
    @JsonProperty("OrderStatus")
    @Schema(description = "订单状态")
    private Integer orderStatus;

    /**
     * 拼单状态
     */
    @JsonProperty("GroupStatus")
    @Schema(description = "拼单状态")
    private Integer groupStatus;

    /**
     * 积分扣减状态
     */
    @JsonProperty("ScoreStatus")
    @Schema(description = "积分扣减状态")
    private Integer scoreStatus;

    /**
     * 团购类型
     */
    @JsonProperty("TuanType")
    @Schema(description = "团购类型")
    private Integer tuanType;

    /**
     * 购买数量
     */
    @JsonProperty("Count")
    @Schema(description = "购买数量")
    private Integer count;

    /**
     * 积分抵扣金额
     */
    @JsonProperty("ScorePrice")
    @Schema(description = "积分抵扣金额")
    private BigDecimal scorePrice;

    /**
     * 总价
     */
    @JsonProperty("TotalPrice")
    @Schema(description = "总价")
    private BigDecimal totalPrice;

    /**
     * 退款单单号
     */
    @JsonProperty("RefundOrderId")
    @Schema(description = "退款单单号")
    private String refundOrderId = "";
}
