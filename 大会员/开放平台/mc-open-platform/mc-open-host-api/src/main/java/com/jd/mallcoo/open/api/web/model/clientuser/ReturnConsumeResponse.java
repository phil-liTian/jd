package com.jd.mallcoo.open.api.web.model.clientuser;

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
