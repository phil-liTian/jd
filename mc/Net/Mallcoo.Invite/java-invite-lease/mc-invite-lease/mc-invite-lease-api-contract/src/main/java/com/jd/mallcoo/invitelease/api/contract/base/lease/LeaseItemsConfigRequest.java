package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借物品配置请求")
public class LeaseItemsConfigRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}