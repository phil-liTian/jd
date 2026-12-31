package com.jd.mallcoo.tuan.api.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.math.BigDecimal;

@Data
public class SubsidyDataExtend {
    @Schema(description = "补差金额,只有当需要补差的时候才能传入这个字段")
    @JsonProperty("SubsidyAmount")
    private BigDecimal subsidyAmount;

    @Schema(description = "是否要补差，注意这个字段如果传是")
    @JsonProperty("NeedSubsidy")
    private boolean needSubsidy;

    @Schema(description = "补差描述")
    @JsonProperty("Description")
    private String description;

    @Schema(description = "补差金额来源业务")
    @JsonProperty("SubsidyBusiness")
    private Integer subsidyBusiness;
}
