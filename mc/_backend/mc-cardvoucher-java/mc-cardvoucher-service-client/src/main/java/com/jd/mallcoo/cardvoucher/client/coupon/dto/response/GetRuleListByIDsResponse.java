package com.jd.mallcoo.cardvoucher.client.coupon.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID获取规则列表响应
 */
@Data
@Accessors(chain = true)
public class GetRuleListByIDsResponse {
    private List<RuleItem> list;
    
    @Data
    @Accessors(chain = true)
    public static class RuleItem {
        private Long id;
        private String ruleName;
        private String ruleType;
    }
}