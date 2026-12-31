package com.jd.mallcoo.tuan.service.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class MallModel {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("MallName")
    @Schema(description = "商场名称")
    private String mallName;

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有CRM商场ID")
    private Long privateCRMMallID;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
