package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.math.BigDecimal;
import java.util.List;

/**
 * 订单详情详情传输对象
 */
@EqualsAndHashCode(callSuper = true)
@Data
@Schema(description = "订单详情详情传输对象")
public class OrderItemDetailDto extends OrderItemDto {
    /*

    团购大图 */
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
     * 团购版本
     */
    @Schema(description = "团购版本")
    @JsonProperty("TuanVersion")
    private Integer tuanVersion;
    /**
     * 团购Id
     */
    @Schema(description = "团购Id")
    @JsonProperty("TuanId")
    private Long tuanId;
    @JsonProperty("OrderTotalPrice")
    private BigDecimal orderTotalPrice;

    @JsonProperty("OrderItemCount")
    private Integer orderItemCount;

    @JsonProperty("RefundOrderItemCount")
    private Integer refundOrderItemCount;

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
    private long usedScore;
    /**
     * 拼团价
     */
    @Schema(description = "拼团价")
    @JsonProperty("GroupPrice")
    private BigDecimal groupPrice;
    /**
     * 拼单Id
     */
    @Schema(description = "拼单Id")
    @JsonProperty("GroupId")
    private Long groupId;
    @JsonProperty("RefundOrderItemList")
    private List<RefundOrderItemInfo> refundOrderItemList;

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
}
