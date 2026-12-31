package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 活动详情信息
 */
@Data
public class GoodsDetail {
    @Schema(description = "活动详情")
    @JsonProperty("activityDetail")
    private ActivityDetail activityDetail;

    @Schema(description = "活动信息列表")
    @JsonProperty("activityInfos")
    private List<ActivityInfo> activityInfos;

    @Schema(description = "当前是否活跃")
    @JsonProperty("currentActive")
    private boolean currentActive;

    @Schema(description = "商品id")
    @JsonProperty("goodsId")
    private long goodsId;
}
