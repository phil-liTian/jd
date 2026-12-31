package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class OrderDto {
    /**
     * 订单号（支付单号）
     */
    @Schema(description = "订单号（支付单号）")
    @JsonProperty("Id")
    private String id;

    /**
     * 团购ID
     */
    @Schema(description = "团购ID")
    @JsonProperty("TuanId")
    private long tuanId;

    /**
     * 团购版本
     */
    @Schema(description = "团购版本")
    @JsonProperty("TuanVersion")
    private int tuanVersion;

    /**
     * 团购大图
     */
    @Schema(description = "团购大图")
    @JsonProperty("TuanBigImage")
    private String tuanBigImage;

    /**
     * 团购小图
     */
    @Schema(description = "团购小图")
    @JsonProperty("TuanSmallImage")
    private String tuanSmallImage;

    /**
     * 团购名称
     */
    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

    /**
     * 团购限购数量
     */
    @Schema(description = "团购限购数量")
    @JsonProperty("TuanBuyLimit")
    private int tuanBuyLimit;

    /**
     * 市场价
     */
    @Schema(description = "市场价")
    @JsonProperty("MarketPrice")
    private BigDecimal marketPrice;

    /**
     * 团购价
     */
    @Schema(description = "团购价")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

    /**
     * 购买数量
     */
    @Schema(description = "购买数量")
    @JsonProperty("Count")
    private int count;

    /**
     * 总价
     */
    @Schema(description = "总价")
    @JsonProperty("TotalPrice")
    private BigDecimal totalPrice;

    /**
     * 支付现金
     */
    @Schema(description = "支付现金")
    @JsonProperty("PayCash")
    private BigDecimal payCash;

    /**
     * 订单状态
     */
    @Schema(description = "订单状态")
    @JsonProperty("OrderStatus")
    private Integer orderStatus;

    /**
     * 系统退款单号
     */
    @Schema(description = "系统退款单号")
    @JsonProperty("SystemRefundOrderId")
    private String systemRefundOrderId;

    /**
     * 现金支付状态
     */
    @Schema(description = "现金支付状态")
    @JsonProperty("CashPayStatus")
    private Integer cashPayStatus;

    /**
     * 创建时间戳
     */
    @Schema(description = "创建时间戳")
    @JsonProperty("CreateTimestamp")
    private long createTimestamp;

    /**
     * 过期时间戳
     */
    @Schema(description = "过期时间戳")
    @JsonProperty("ExpireTimestamp")
    private long expireTimestamp;

    /**
     * 支付渠道
     */
    @Schema(description = "支付渠道")
    @JsonProperty("Channel")
    private int channel;

    /**
     * 支付单已创建
     */
    @Schema(description = "支付单已创建")
    @JsonProperty("PayOrderCreated")
    private boolean payOrderCreated;

    /**
     * 支付中心订单号
     */
    @Schema(description = "支付中心订单号")
    @JsonProperty("PayOrderId")
    private String payOrderId;

    /**
     * 买家留言标题
     */
    @Schema(description = "买家留言标题")
    @JsonProperty("BuyerMsgTitle")
    private String buyerMsgTitle;

    /**
     * 买家留言
     */
    @Schema(description = "买家留言")
    @JsonProperty("BuyerMsg")
    private String buyerMsg;

    @Schema(description = "是否可以退款")
    @JsonProperty("IsCanRefund")
    private boolean canRefund;

    @Schema(description = "是否全部已退款")
    @JsonProperty("IsAllRefunded")
    private boolean allRefunded;

    /**
     * 系统时间戳
     */
    @Schema(description = "系统时间戳")
    @JsonProperty("ServiceTimestamp")
    private long serviceTimestamp;

    /**
     * 拼单Id
     */
    @Schema(description = "拼单Id")
    @JsonProperty("GroupId")
    private long groupId;

    /**
     *拼单状态
     */
    @Schema(description = "拼单状态")
    @JsonProperty("GroupStatus")
    private Integer groupStatus;

    /**
     * 积分抵扣金额
     */
    @Schema(description = "积分抵扣金额")
    @JsonProperty("ScorePrice")
    private BigDecimal scorePrice;

    /**
     * 使用的积分
     */
    @Schema(description = "使用的积分")
    @JsonProperty("UsedScore")
    private BigDecimal usedScore;

    /**
     * 拼团价
     */
    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;

    /**
     * 积分状态
     */
    @Schema(description = "积分状态")
    @JsonProperty("ScoreStatus")
    private Integer scoreStatus;

    /**
     * 拼主价
     */
    @Schema(description = "拼主价")
    @JsonProperty("GroupMasterPrice")
    private BigDecimal groupMasterPrice;

    /**
     * 会员优惠价格
     */
    @Schema(description = "会员优惠价格")
    @JsonProperty("MemberDiscountPrice")
    private BigDecimal memberDiscountPrice;

    /**
     * 付费会员优惠价格
     */
    @Schema(description = "付费会员优惠价格")
    @JsonProperty("PaidMemberDiscountPrice")
    private BigDecimal paidMemberDiscountPrice;

    /**
     * 是否拼主
     */
    @Schema(description = "是否拼主")
    @JsonProperty("IsGroupMaster")
    private boolean groupMaster;

    /**
     * 是否支持动态抵扣积分
     */
    @Schema(description = "是否支持动态抵扣积分")
    @JsonProperty("IsAllowDynamicDeduct")
    private boolean allowDynamicDeduct;

    /**
     * 是否兼容全积分支付，用于兼容老版本积分支付
     */
    @Schema(description = "是否兼容全积分支付，用于兼容老版本积分支付")
    @JsonProperty("IsCompatFullScore")
    private boolean compatFullScore;

    /**
     * 发券状态
     */
    @Schema(description = "发券状态")
    @JsonProperty("SendCouponStatus")
    private Integer sendCouponStatus;
}