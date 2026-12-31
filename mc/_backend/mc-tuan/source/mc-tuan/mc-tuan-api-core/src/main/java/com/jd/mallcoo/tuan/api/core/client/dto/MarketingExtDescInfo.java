package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class MarketingExtDescInfo {
    @Schema(description = "当前购买机会")
    @JsonProperty("currBuyChance")
    private int currBuyChance;

    @Schema(description = "总购买机会")
    @JsonProperty("totalBuyChance")
    private int totalBuyChance;
}
