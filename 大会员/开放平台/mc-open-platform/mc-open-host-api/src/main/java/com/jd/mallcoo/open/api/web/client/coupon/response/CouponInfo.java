package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;

/**
 * 券信息
 */
@Data
public class CouponInfo {
    private Long couponID;
    private String vCode;
    private String couponRuleNo;
    private Integer couponType;
    private String name;
    private String subtitle;
    private Double deductible;
    private Double discountAmount;
    private Double reduceMoney;
    private Double insteadMoney;
    private Date enableTime;
    private Date overdueTime;
    private Date insteadTime;
    private Integer useState;
    private String exchangeInfo;
    private String youHuiInfo;
}