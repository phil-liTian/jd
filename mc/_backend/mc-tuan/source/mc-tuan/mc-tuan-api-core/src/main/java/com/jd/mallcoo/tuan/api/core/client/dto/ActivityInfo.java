package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "活动信息")
public class ActivityInfo {

    @Schema(description = "活动描述")
    @JsonProperty("description")
    private String description;

    @Schema(description = "活动标签")
    @JsonProperty("label")
    private String label;

    @Schema(description = "活动标题")
    @JsonProperty("title")
    private String title;

    private String activityName;

    private String activityLabel;
}
