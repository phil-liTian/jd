package com.jd.mallcoo.cardvoucher.contract.dto.mp.audit;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.RuleEditVerifyModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 获取要审核的券模板相关信息 返回Model
 */
@Data
@Schema(description = "获取要审核的券模板相关信息 返回Model")
public class GetAuditRuleInfoModel {

    /**
     * 更正之前的券模板信息
     */
    @JsonProperty("RuleBefore")
    @Schema(description = "更正之前的券模板信息")
    private RuleEditVerifyModel ruleBefore;

    /**
     * 更正之后的券模板信息
     */
    @JsonProperty("RuleAfter")
    @Schema(description = "更正之后的券模板信息")
    private RuleEditVerifyModel ruleAfter;

    /**
     * 是否做过更正
     */
    @JsonProperty("IsAdjust")
    @Schema(description = "是否做过更正")
    private Boolean isAdjust;

    /**
     * 审核记录
     */
    @JsonProperty("AuditRecord")
    @Schema(description = "审核记录")
    private AuditRecordModel auditRecord;
}
