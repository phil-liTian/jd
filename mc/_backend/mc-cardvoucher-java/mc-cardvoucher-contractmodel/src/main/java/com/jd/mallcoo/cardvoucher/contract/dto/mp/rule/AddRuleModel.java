package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 新增券模板返回Model
 */
@Data
@Schema(description = "新增券模板返回Model")
public class AddRuleModel {

    /**
     * 新增的券模板ID
     */
    @JsonProperty("RuleID")
    @Schema(description = "新增的券模板ID")
    private Long ruleID;

    /**
     * 新增的券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "新增的券模板编号")
    private String ruleNo;
}
