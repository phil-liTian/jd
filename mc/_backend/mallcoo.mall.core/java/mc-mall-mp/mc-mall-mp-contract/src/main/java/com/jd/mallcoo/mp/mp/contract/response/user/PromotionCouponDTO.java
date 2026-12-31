package com.jd.mallcoo.mp.mp.contract.response.user;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 活动优惠对应券商场Or商户DTO
 */
@Data
@Schema(description = "活动优惠对应券")
public class PromotionCouponDTO {

    @JsonProperty("CouponRuleID")
    @Schema(description = "券规则ID")
    private Long couponRuleID;

    @JsonProperty("IsMallCoupon")
    @Schema(description = "是否商场券")
    private Boolean isMallCoupon;

    @JsonProperty("ShopIDList")
    @Schema(description = "券对应商户集合")
    private List<Long> shopIDList;
}