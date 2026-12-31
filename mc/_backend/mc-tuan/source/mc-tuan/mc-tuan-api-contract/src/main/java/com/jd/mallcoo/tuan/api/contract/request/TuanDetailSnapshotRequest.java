package com.jd.mallcoo.tuan.api.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

@EqualsAndHashCode(callSuper = true)
@Data
@Schema(description = "团购详情快照请求")
public class TuanDetailSnapshotRequest extends TuanDetailRequest {
    @Schema(description = "团购版本")
    @JsonProperty("Version")
    private int version;
}
