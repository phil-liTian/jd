package com.jd.mallcoo.mp.common.client.catering.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 订单规则模型
 * 对应 C#: GetOrderRulesModel
 */
@Data
@Accessors(chain = true)
public class GetOrderRulesModel {
    
    /** 规则ID */
    private Long ruleID;
    
    /** 规则名称 */
    private String ruleName;
    
    /** 规则配置 */
    private String config;
}