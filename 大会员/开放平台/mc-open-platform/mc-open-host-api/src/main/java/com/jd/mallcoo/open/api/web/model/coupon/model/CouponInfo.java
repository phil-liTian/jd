package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 券基本信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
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
