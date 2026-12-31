package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借物品详情请求")
public class LeaseItemRequest {

    @JsonProperty("ID")
    @Schema(description = "物品ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}