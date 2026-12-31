package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 获取券投放规则管理信息请求
 */
@Data
public class GetPutInCouponRuleManageParam {
    private Long mallID;
    private List<String> picmIDList;
}