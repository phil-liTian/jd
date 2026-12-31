package com.jd.mallcoo.open.api.web.client.gift.request;

import lombok.Data;

/**
 * 新增用户套餐限制请求
 */
@Data
public class AddUserPackageLimitRequest {
    private Long userId;
    private Integer count;
    private Long packageRuleId;
    private Long mallid;
}