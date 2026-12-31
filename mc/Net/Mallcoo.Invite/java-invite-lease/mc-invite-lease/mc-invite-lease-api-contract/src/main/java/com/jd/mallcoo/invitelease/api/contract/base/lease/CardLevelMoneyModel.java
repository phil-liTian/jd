package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "不同卡级金额")
public class CardLevelMoneyModel {

    @JsonProperty("Title")
    @Schema(description = "会员卡名称")
    private String title;

    @JsonProperty("CardLevel")
    @Schema(description = "会员卡等级[0~10 数字越大等级越高]")
    private Integer cardLevel;

    @JsonProperty("CardID")
    @Schema(description = "卡ID")
    private Long cardID;

    @JsonProperty("Money")
    @Schema(description = "金额")
    private Double money;
}