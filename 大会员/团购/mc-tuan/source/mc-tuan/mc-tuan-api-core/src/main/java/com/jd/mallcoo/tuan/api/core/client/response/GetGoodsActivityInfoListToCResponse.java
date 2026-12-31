package com.jd.mallcoo.tuan.api.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.api.core.client.dto.ActivityInfo;
import com.jd.mallcoo.tuan.api.core.client.dto.ActivityDetail;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

@Data
@Schema(description = "查询商品涉及的活动信息响应")
public class GetGoodsActivityInfoListToCResponse {

    @Schema(description = "活动详情")
    @JsonProperty("activityDetail")
    private ActivityDetail activityDetail;

    @Schema(description = "活动信息列表")
    @JsonProperty("activityInfoList")
    private List<ActivityInfo> activityInfoList;

    @Schema(description = "当前是否有效")
    @JsonProperty("currentActive")
    private boolean currentActive;
}
