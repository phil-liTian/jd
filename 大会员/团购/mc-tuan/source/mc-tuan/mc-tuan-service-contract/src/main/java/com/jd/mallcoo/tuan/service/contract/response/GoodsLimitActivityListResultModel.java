package com.jd.mallcoo.tuan.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.service.contract.dto.GoodsLimitActivityResultModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

@Data
public class GoodsLimitActivityListResultModel {

    /**
     * 活动列表
     */
    @Schema(description = "活动列表")
    @JsonProperty("ActivityList")
    private List<GoodsLimitActivityResultModel> activityList = new ArrayList<>();

    /**
     * 记录条数
     */
    @Schema(description = "记录条数")
    @JsonProperty("Count")
    private long count = 0;
}
