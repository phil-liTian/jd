package com.jd.mallcoo.cardvoucher.contract.dto.mp.audit;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.openapi.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券模板审核接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class AuditRuleRequest extends BaseParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * 券模板ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "券模板ID")
    private Long ruleID;

    /**
     * 审核结果
     *
     * <p>枚举类型: ActiveStatus</p>
     */
    @JsonProperty("ResultStatus")
    @Schema(description = "审核结果")
    private Integer resultStatus;

    /**
     * 审核意见
     */
    @JsonProperty("Opinion")
    @Schema(description = "审核意见")
    private String opinion;
}
