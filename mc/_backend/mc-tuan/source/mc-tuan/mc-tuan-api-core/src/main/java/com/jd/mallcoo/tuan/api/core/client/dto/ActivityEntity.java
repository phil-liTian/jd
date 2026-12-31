package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "营销活动实体")
public class ActivityEntity {

    @Schema(description = "所属活动id")
    @JsonProperty("activityId")
    private Long activityId;

    @Schema(description = "活动规则种类id")
    @JsonProperty("activityRuleId")
    private Integer activityRuleId;

}
