package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 券基本信息entity
 */
@Data
public class GetInfoGroupCoupon {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 事务ID【三级渠道ID】
     */
    @JsonProperty("BussinessID")
    @Schema(description = "事务ID【三级渠道ID】")
    private String bussinessID;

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
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    private LocalDateTime operatorTime;

    /**
     * 券有效期描述
     */
    @JsonProperty("ValidityPeriod")
    @Schema(description = "券有效期描述")
    private String validityPeriod;

    /**
     * 接近过期的描述
     */
    @JsonProperty("ValidityPeriodNear")
    @Schema(description = "接近过期的描述")
    private String validityPeriodNear;

    /**
     * 使用状态（单券状态）
     * <p>枚举类型: UseCouponState</p>
     */
    @JsonProperty("UseState")
    @Schema(description = "使用状态（单券状态）")
    private Integer useState;

    /**
     * 状态
     * <p>枚举类型: State</p>
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;
}
