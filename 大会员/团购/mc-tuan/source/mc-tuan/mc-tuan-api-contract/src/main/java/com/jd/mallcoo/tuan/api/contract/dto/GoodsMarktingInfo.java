package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 营销活动影响因子
 * 目前影响因子有开团开始时间和结束时间，库存，未来可能有价格，等等
 * 注意影响因子不和人有关联，具体的关联逻辑会在确认的时候进行确认
 */
@Data
@Schema(description = "营销活动影响因子")
public class GoodsMarktingInfo {

    @Schema(description = "团购ID")
    @JsonProperty("TuanId")
    private long tuanId;

    @Schema(description = "开始时间")
    @JsonProperty("StartDateTime")
    private LocalDateTime startDateTime;

    @Schema(description = "结束时间")
    @JsonProperty("EndDateTime")
    private LocalDateTime endDateTime;

    @Schema(description = "库存")
    @JsonProperty("Stock")
    private Integer stock;

    @Schema(description = "关键字段，表示当前是否有效")
    @JsonProperty("IsActive")
    private boolean isActive;

    @Schema(description = "活动详情列表")
    @JsonProperty("ActivityDetailList")
    private List<ActivityDetail> activityDetailList;
}