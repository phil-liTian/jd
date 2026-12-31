package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

/**
 * 会员优惠DTO
 */
@Data
@Schema(description = "会员优惠")
public class MemberBenefitDTO {

    @JsonProperty("MallCardTypeID")
    @Schema(description = "会员类型编号")
    private Long mallCardTypeID;

    @JsonProperty("MallCardTypeName")
    @Schema(description = "会员类型名称")
    private String mallCardTypeName;

    @JsonProperty("BenefitAmount")
    @Schema(description = "优惠金额")
    private BigDecimal benefitAmount;

    @JsonProperty("BenefitBonus")
    @Schema(description = "优惠积分")
    private BigDecimal benefitBonus;

    @JsonProperty("IsSVip")
    @Schema(description = "是否付费会员")
    private Boolean isSVip;
}