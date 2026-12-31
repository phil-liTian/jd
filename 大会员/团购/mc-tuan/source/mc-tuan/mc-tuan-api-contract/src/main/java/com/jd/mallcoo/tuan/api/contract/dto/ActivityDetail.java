package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "活动详情")
public class ActivityDetail {

    @Schema(description = "活动标签名称")
    @JsonProperty("ActivityTagName")
    private String activityTagName;

    @Schema(description = "活动描述")
    @JsonProperty("ActivityDesciption")
    private String activityDesciption;
}
