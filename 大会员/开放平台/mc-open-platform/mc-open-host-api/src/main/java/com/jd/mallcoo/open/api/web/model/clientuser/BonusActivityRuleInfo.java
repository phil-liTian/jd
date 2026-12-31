package com.jd.mallcoo.open.api.web.model.clientuser;

import lombok.Data;

/**
 * 积分活动规则信息
 */
@Data
public class BonusActivityRuleInfo {
    private Long ruleID;
    private String ruleName;
    private Double bonus;
}
