package com.jd.mallcoo.open.api.web.client.user.response;

import lombok.Data;

/**
 * 退货退积分响应
 */
@Data
public class ReturnConsumeResponse {
    private Long currentReturnID;
    private Double realBonus;
    private Double bonusDifference;
}