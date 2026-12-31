package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 积分活动规则信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MBonusActivityRuleInfo {

    /**
     * 规则名称
     */
    @JsonProperty("RuleName")
    private String ruleName;

    /**
     * 规则ID
     */
    @JsonProperty("RuleID")
    private Long ruleID;

    /**
     * 积分
     */
    @JsonProperty("Bonus")
    private Integer bonus;
}
