package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.time.LocalDateTime;

/**
 * 活动报名订单导出
 */
@Data
@Schema(description = "活动报名订单导出")
public class ActivityOrderExportModel {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "开始时间")
    private LocalDateTime startTime;

    /**
     * 结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "结束时间")
    private LocalDateTime endTime;

    /**
     * 订单号
     */
    @JsonProperty("OrderNo")
    @Schema(description = "订单号")
    private String orderNo;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号")
    private String mobile;

    /**
     * 活动ID
     */
    @JsonProperty("PromotionID")
    @Schema(description = "活动ID")
    private Long promotionID;

    /**
     * 支付渠道
     */
    @JsonProperty("PayChannel")
    @Schema(description = "支付渠道")
    private int payChannel;

    /**
     * 订单状态
     * <p>枚举类型: PromotionOrderStatus</p>
     */
    @JsonProperty("PromotionOrderStatus")
    @Schema(description = "订单状态")
    private Integer promotionOrderStatus;

    /**
     * 报名状态
     * <p>枚举类型: PromotionSignStatus</p>
     */
    @JsonProperty("PromotionSignStatus")
    @Schema(description = "报名状态")
    private Integer promotionSignStatus;

    /**
     * 活动名称
     */
    @JsonProperty("PromotionName")
    @Schema(description = "活动名称")
    private String promotionName;

    /**
     * 发券状态
     * <p>枚举类型: PromotionCouponStatus</p>
     */
    @JsonProperty("PromotionCouponStatus")
    @Schema(description = "发券状态")
    private Integer promotionCouponStatus;

    /**
     * 退款状态
     * <p>枚举类型: PromotionRefundStatus</p>
     */
    @JsonProperty("PromotionRefundStatus")
    @Schema(description = "退款状态")
    private Integer promotionRefundStatus;
}
