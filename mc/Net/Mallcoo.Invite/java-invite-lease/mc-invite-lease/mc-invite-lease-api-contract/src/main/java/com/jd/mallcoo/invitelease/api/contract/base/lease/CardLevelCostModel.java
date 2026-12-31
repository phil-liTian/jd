package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "不同卡级金额")
public class CardLevelCostModel {

    @JsonProperty("Title")
    @Schema(description = "会员卡名称")
    private String title;

    @JsonProperty("CardID")
    @Schema(description = "卡ID")
    private Long cardID;

    @JsonProperty("Amount")
    @Schema(description = "押金金额")
    private Double amount;

    @JsonProperty("Money")
    @Schema(description = "使用费金额")
    private Double money;
}