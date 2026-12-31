package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借订单列表请求")
public class LeaseOrdersRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("Status")
    @Schema(description = "订单状态")
    private Integer status;

    @JsonProperty("PageIndex")
    @Schema(description = "页码")
    private Integer pageIndex;

    @JsonProperty("PageSize")
    @Schema(description = "每页大小")
    private Integer pageSize;
}