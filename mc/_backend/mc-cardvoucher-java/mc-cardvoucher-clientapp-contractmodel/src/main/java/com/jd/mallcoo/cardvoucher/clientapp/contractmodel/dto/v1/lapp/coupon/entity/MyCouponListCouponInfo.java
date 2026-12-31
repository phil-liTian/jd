package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券详情实体-[我的券包列表页面]
 */
@Data
public class MyCouponListCouponInfo {

    /**
     * 卡券ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券ID")
    private Long id;

    /**
     * 卡券规则ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券规则ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 副标题
     */
    @JsonProperty("Subtitle")
    @Schema(description = "副标题")
    private String subtitle;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 启用时间
     */
    @JsonProperty("EnableTime")
    @Schema(description = "启用时间")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @JsonProperty("OverdueTime")
    @Schema(description = "过期时间")
    private LocalDateTime overdueTime;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 微信领取状态
     * <p>枚举类型: ReceiveState</p>
     */
    @JsonProperty("WXReceiveState")
    @Schema(description = "微信领取状态")
    private Integer wxReceiveState;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriodDesc")
    @Schema(description = "券有效期描述")
    private String validityPeriodDesc;
}
