package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "租借物品配置模型")
public class LeaseItemsConfigModel {

    @JsonProperty("BookStatisticsCount")
    @Schema(description = "预约总数")
    private Integer bookStatisticsCount;

    @JsonProperty("IsOnlyReservation")
    @Schema(description = "仅预约")
    private boolean isOnlyReservation;

    @JsonProperty("LeaseCountLimit")
    @Schema(description = "单人租借物品总数")
    private Integer leaseCountLimit;
}