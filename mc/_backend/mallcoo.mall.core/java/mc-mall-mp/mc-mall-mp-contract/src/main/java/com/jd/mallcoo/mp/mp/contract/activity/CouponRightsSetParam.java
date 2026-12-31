package com.jd.mallcoo.mp.mp.contract.activity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券优惠规则设置
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券优惠规则设置")
public class CouponRightsSetParam extends BaseParam {

    /**
     * ID
     */
    @JsonProperty("ID")
    @Schema(description = "ID")
    private Long id;

    /**
     * 券类型 1|代金券
     */
    @JsonProperty("CouponType")
    @Schema(description = "券类型 1|代金券")
    private int couponType;

    /**
     * 券使用限制  1:每天x张|2:每次(单)x张|0:不限
     */
    @JsonProperty("CouponLimitType")
    @Schema(description = "券使用限制")
    private int couponLimitType;

    /**
     * 券使用限制 设定每天使用张数
     */
    @JsonProperty("CouponUseNumber")
    @Schema(description = "券使用限制 设定每天使用张数")
    private int couponUseNumber;

    /**
     * 券使用限制 设定每次使用张数
     */
    @JsonProperty("CouponUseNumberEverytime")
    @Schema(description = "券使用限制 设定每次使用张数")
    private int couponUseNumberEverytime;

    /**
     * 是否智选
     */
    @JsonProperty("IsIntellegent")
    @Schema(description = "是否智选")
    private boolean isIntellegent;
}
