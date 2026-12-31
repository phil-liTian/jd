package com.jd.mallcoo.tuan.service.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class GetMallInfoRequest {
    @Schema(description = "商场ID【必填】")
    @JsonProperty("MallID")
    private long mallId;

    public GetMallInfoRequest(long mallId) {
        this.mallId = mallId;
    }
}
