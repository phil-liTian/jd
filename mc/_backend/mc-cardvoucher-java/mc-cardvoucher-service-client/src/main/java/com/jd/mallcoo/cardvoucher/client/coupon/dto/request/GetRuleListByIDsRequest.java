package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 根据ID获取规则列表请求
 */
@Data
@Accessors(chain = true)
public class GetRuleListByIDsRequest {
    private Long mallId;
    private List<Long> ruleIds;
}