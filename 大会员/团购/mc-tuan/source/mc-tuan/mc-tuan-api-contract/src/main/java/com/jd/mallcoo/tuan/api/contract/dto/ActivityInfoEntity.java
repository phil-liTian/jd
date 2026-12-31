package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "营销活动数据")
public class ActivityInfoEntity {

    @Schema(description = "活动详情列表")
    @JsonProperty("activityDetails")
    private List<ActivityDetail> activityDetails;
}
