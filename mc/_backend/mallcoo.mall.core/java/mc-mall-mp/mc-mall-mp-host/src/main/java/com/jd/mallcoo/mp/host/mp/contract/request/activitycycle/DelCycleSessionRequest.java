package com.jd.mallcoo.mp.host.mp.contract.request.activitycycle;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除场次数据请求
 */
@Data
@Schema(description = "删除场次数据请求")
public class DelCycleSessionRequest {

    /**
     * 父周期ID
     */
    @JsonProperty("parentCycleID")
    @Schema(description = "父周期ID")
    private String parentCycleID;

    /**
     * 场次ID
     */
    @JsonProperty("sessionID")
    @Schema(description = "场次ID")
    private Long sessionID;

    /**
     * 活动周期ID
     */
    @JsonProperty("actCycleID")
    @Schema(description = "活动周期ID")
    private String actCycleID;
}
