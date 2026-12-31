package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;
import java.util.List;

/**
 * 获取规则列表请求
 */
@Data
@Accessors(chain = true)
public class GetRulesRequest {
    private Long mallId;
    private List<Long> ruleIds;
    private Integer pageIndex;
    private Integer pageSize;
}