package com.jd.mallcoo.invitelease.api.contract.base.lease;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

@Data
@Schema(description = "服务费")
public class ServiceChargeModel {

    @JsonProperty("ServiceType")
    @Schema(description = "服务类型 0按次 1按时长")
    private Integer serviceType;

    @JsonProperty("Money")
    @Schema(description = "金额")
    private Double money;

    @JsonProperty("CardLevelMoneyList")
    @Schema(description = "不同卡级服务费")
    private List<CardLevelMoneyModel> cardLevelMoneyList;
}