package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

@Data
public class PutInEntity {

    @Schema(description = "卡券ID")
    @JsonProperty("CardVoucherRuleID")
    private long cardVoucherRuleId;

    @Schema(description = "投放ID")
    @JsonProperty("PutInID")
    private long putInId;

    @Schema(description = "券平台类别")
    @JsonProperty("PlatformType")
    private Integer platformType;

    @Schema(description = "支持的能力集合")
    @JsonProperty("IncludeSupportList")
    private List<Integer> includeSupportList;

    // 默认构造函数
    public PutInEntity() {
        includeSupportList = new ArrayList<>();
    }
}
