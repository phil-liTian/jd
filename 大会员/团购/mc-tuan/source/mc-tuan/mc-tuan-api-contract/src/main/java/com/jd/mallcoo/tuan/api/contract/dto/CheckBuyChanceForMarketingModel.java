package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CheckBuyChanceForMarketingModel {
    @Schema(description = "是否营销活动购买机会限购")
    @JsonProperty("IsBuyChanceLimit")
    private boolean isBuyChanceLimit;
}
