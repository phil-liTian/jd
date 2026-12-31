package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.MarketingExtDescInfo;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class MarketingCheckChanceResponse {
    @JsonProperty("IsActivityGoods")
    private Boolean isActivityGoods;

    @JsonProperty("HasChance")
    private Boolean hasChance;

    @JsonProperty("NoChanceMsg")
    private String noChanceMsg;

    @Schema(description = "额外说明信息")
    @JsonProperty("extDesc")
    private MarketingExtDescInfo extDesc;
}
