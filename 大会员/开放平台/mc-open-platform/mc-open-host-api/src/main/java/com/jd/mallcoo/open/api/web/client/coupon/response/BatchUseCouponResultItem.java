package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;

/**
 * 批量核销券结果项
 */
@Data
public class BatchUseCouponResultItem {
    private String couponRuleNo;
    private String vCode;
    private Date operatorTime;
    private Integer code;
    private String codeMsg;
}