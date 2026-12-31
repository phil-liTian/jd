package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetShopTuanListRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallID;

    /**
     * 店铺ID
     */
    @Schema(description = "店铺ID")
    @JsonProperty("ShopID")
    private long shopID;
}
