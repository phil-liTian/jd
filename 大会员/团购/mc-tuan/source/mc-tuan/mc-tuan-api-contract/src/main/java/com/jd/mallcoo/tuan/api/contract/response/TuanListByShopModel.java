package com.jd.mallcoo.tuan.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "根据商场ID与商家集合判断是否存在有效团购")
public class TuanListByShopModel {

    @Schema(description = "商家ID")
    @JsonProperty("ShopID")
    private Long shopId;

    @Schema(description = "是否存在有效团购")
    @JsonProperty("Exist")
    private Boolean exist;

}
