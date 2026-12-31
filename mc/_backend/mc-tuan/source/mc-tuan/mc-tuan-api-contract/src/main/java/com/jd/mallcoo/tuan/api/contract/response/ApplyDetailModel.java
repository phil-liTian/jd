package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.contract.dto.RefundOrderDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class ApplyDetailModel {
    @Schema(description = "退款订单")
    @JsonProperty("RefundOrder")
    private RefundOrderDto refundOrder;

    @Schema(description = "团购名称")
    @JsonProperty("TuanName")
    private String tuanName;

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

    @Schema(description = "订单项数量")
    @JsonProperty("OrderItemCount")
    private int orderItemCount;

    @Schema(description = "订单总价")
    @JsonProperty("OrderTotalPrice")
    private BigDecimal orderTotalPrice;

    @Schema(description = "退款数量")
    @JsonProperty("RefundNum")
    private int refundNum;

    @Schema(description = "团购价格")
    @JsonProperty("TuanPrice")
    private BigDecimal tuanPrice;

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
    private long groupId;

    /**
     * 团购类型
     */
    @Schema(description = "团购类型")
    @JsonProperty("TuanType")
    private Integer tuanType;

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
