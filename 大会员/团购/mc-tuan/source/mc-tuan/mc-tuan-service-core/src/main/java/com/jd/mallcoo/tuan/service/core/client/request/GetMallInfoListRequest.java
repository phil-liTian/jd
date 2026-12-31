package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetMallInfoListRequest {

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    @JsonProperty("MainID")
    @Schema(description = "主数据ID")
    private String mainID;

    @JsonProperty("PrivateCRMMallID")
    @Schema(description = "私有CRM商场ID")
    private Long privateCRMMallID;


}
