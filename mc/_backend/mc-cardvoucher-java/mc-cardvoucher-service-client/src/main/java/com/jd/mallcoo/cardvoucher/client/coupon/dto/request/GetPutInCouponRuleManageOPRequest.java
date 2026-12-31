package com.jd.mallcoo.cardvoucher.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * OpenAPI-获取投放规则管理请求
 */
@Data
@Accessors(chain = true)
public class GetPutInCouponRuleManageOPRequest {
    private Long mallId;
    private Long ruleId;
    private Integer pageIndex;
    private Integer pageSize;
}