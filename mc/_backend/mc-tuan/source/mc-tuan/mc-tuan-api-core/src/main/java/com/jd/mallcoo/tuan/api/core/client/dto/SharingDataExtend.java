package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
public class SharingDataExtend {
    @Schema(description = "分账信息")
    @JsonProperty("SharingData")
    private List<SharingData> sharingData;

    @Schema(description = "是否要进行分账")
    @JsonProperty("NeedShare")
    private boolean needShare;

    @Schema(description = "是否要冻结")
    @JsonProperty("NeedFreeze")
    private boolean needFreeze;

    @Schema(description = "是否要异步分账，如需异步分账，请设置为true")
    @JsonProperty("NeedAsyncShare")
    private boolean needAsyncShare;
}
