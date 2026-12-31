package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "根据商场ID与商家集合判断是否存在有效团购")
public class GetTuanByShopRequest {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallId;

    @Schema(description = "商家集合")
    @JsonProperty("ShopIDList")
    private List<Long> shopIdList;

}
