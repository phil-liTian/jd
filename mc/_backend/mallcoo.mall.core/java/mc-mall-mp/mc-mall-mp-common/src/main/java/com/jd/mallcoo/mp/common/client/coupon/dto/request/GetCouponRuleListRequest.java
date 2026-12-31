package com.jd.mallcoo.mp.common.client.coupon.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取优惠券规则列表请求
 * 对应 C#: QueryCoupon.GetCouponRuleListParam
 */
@Data
@Accessors(chain = true)
public class GetCouponRuleListRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 页码 */
    private Integer pageIndex;
    
    /** 每页大小 */
    private Integer pageSize;
    
    /** 状态 */
    private Integer status;
    
    /** 规则名称 */
    private String ruleName;
}