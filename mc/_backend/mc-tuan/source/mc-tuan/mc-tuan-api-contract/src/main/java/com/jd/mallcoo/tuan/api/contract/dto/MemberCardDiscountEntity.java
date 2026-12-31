package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "会员等级优惠参数")
public class MemberCardDiscountEntity {

    @Schema(description = "是否开启限购")
    @JsonProperty("IsOpenMemberLevelDiscount")
    private boolean isOpenMemberLevelDiscount;

    @Schema(description = "付费会员优惠")
    @JsonProperty("PaidMemberCardDiscount")
    private List<MallCardDiscountEntity> paidMemberCardDiscount;

    @Schema(description = "会员优惠")
    @JsonProperty("MallCardDiscount")
    private List<MallCardDiscountEntity> mallCardDiscount;
}
