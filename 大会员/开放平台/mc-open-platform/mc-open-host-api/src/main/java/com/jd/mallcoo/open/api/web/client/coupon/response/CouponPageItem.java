package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;

/**
 * 券分页项
 */
@Data
public class CouponPageItem {
    private Long couponID;
    private String vCode;
    private String couponRuleNo;
    private Integer type;
    private Double deductible;
    private Double discountAmount;
    private Date enableTime;
    private String exchangeInfo;
    private Double insteadMoney;
    private Date insteadTime;
    private String name;
    private Date overdueTime;
    private Double reduceMoney;
    private String subtitle;
    private Integer useState;
    private String youHuiInfo;
}