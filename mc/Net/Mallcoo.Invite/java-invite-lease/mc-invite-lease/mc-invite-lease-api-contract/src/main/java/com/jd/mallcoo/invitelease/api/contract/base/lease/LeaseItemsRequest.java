package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借物品列表请求")
public class LeaseItemsRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("PageIndex")
    @Schema(description = "页码，默认1")
    private Integer pageIndex = 1;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小，默认10")
    private Integer pageSize = 10;
}