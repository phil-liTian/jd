package com.jd.mallcoo.tuan.api.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "周期性限购参数")
public class BuyLimitEntity {

    @Schema(description = "是否开启限购")
    @JsonProperty("IsOpenLimit")
    private boolean isOpenLimit;

    @Schema(description = "全局限购")
    @JsonProperty("GeneralBuyLimit")
    private int generalBuyLimit;

    @Schema(description = "每日限购")
    @JsonProperty("DayBuyLimit")
    private int dayBuyLimit;

    @Schema(description = "每周限购")
    @JsonProperty("WeekBuyLimit")
    private int weekBuyLimit;

    @Schema(description = "每月限购")
    @JsonProperty("MonthBuyLimit")
    private int monthBuyLimit;

    @Schema(description = "单次限购")
    @JsonProperty("SingleBuyLimit")
    private int singleBuyLimit;

    @Schema(description = "可购买数量")
    @JsonProperty("BuyableQuantity")
    private int buyableQuantity;
}