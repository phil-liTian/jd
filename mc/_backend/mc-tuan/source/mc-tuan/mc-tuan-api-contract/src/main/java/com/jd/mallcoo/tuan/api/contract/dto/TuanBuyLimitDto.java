package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class TuanBuyLimitDto {
    @Schema(description = "是否开启限购")
    @JsonProperty("IsOpenLimit")
    private boolean isOpenLimit;

    @Schema(description = "限购数量")
    @JsonProperty("BuyLimitQuantity")
    private int buyLimitQuantity;

    @Schema(description = "适用限购类型")
    @JsonProperty("buyLimitType")
    private Integer buyLimitType;

    @Schema(description = "可购买数量")
    @JsonProperty("BuyableQuantity")
    private int buyableQuantity;
}
