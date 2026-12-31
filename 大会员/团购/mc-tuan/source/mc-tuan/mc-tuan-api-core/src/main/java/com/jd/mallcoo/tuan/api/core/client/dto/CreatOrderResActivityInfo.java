package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
public class CreatOrderResActivityInfo {

    @Schema(description = "营销活动id")
    @JsonProperty("ActivityId")
    private long activityId;

    @Schema(description = "营销活动类型")
    @JsonProperty("ActivityRuleId")
    private long activityRuleId;
}
