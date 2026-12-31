package com.jd.mallcoo.tuan.api.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetProjectConfigIDRequest {
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;
}
