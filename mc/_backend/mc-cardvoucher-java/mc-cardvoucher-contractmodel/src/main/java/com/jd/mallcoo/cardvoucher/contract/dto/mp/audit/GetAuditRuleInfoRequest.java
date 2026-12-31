package com.jd.mallcoo.cardvoucher.contract.dto.mp.audit;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取要审核的券模板相关信息 接口入参
 */
@Data
@Schema(description = "获取要审核的券模板相关信息 接口入参")
public class GetAuditRuleInfoRequest {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 券模板ID
     */
    @Schema(description = "券模板ID")
    @JsonProperty("RuleID")
    private Long RuleID;
}
