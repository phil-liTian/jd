package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "活动详情")
public class ActivityDetail {

    @Schema(description = "1全天，2:具体时段")
    @JsonProperty("cycleDayTimeStatus")
    private Integer cycleDayTimeStatus;

    @Schema(description = "结束时间")
    @JsonProperty("endTime")
    private String endTime;

    @Schema(description = "开始时间")
    @JsonProperty("startTime")
    private String startTime;

    @Schema(description = "库存")
    @JsonProperty("stock")
    private Integer stock;

    @Schema(description = "库存限制")
    @JsonProperty("stockLimit")
    private Integer stockLimit;

    @Schema(description = "全局限量购种类")
    @JsonProperty("quotaLimitType")
    private Integer quotaLimitType;
}
