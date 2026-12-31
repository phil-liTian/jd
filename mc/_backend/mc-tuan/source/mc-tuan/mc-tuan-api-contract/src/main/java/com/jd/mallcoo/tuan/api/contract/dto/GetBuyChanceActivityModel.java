package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetBuyChanceActivityModel {
    @Schema(description = "购买机会数量")
    @JsonProperty("BuyChanceTotalLimit")
    private int buyChanceTotalLimit;

    @Schema(description = "是否营销活动购买机会限购")
    @JsonProperty("IsBuyChanceLimit")
    private boolean isBuyChanceLimit;

    @Schema(description = "可使用的购买机会")
    @JsonProperty("CanUseBuyChance")
    private int canUseBuyChance;
}
