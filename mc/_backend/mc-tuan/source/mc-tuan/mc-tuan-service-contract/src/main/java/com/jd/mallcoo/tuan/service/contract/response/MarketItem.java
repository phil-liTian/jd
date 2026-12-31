package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 是否存在
 */
@Data
public class MarketItem {

    /**
     * 是否存在有效促销
     */
    @Schema(description = "是否存在有效促销")
    @JsonProperty("IsHasMarket")
    private Boolean isHasMarket;
}
