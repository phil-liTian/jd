package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 券核销检查结果
 */
@Data
public class GetCouponByVCodeResult {
    private Long couponID;
    private String couponName;
    private String couponRuleNo;
    private String couponSubtitle;
    private Integer couponType;
    private String couponDesc;
    private Date enableTime;
    private Date overdueTime;
    private List<Integer> partTimeList;
    private List<DailyPartTimeItem> dptList;
    private Double singleCosts;
    private Double subsidy;
    private Double reduceMoney;
    private Double deductible;
    private Double discountAmount;
    private Double insteadMoney;
    private Long insteadTime;
    private String exchangeInfo;
    private String promotionInfo;
    private Integer useState;
    private Date useTime;
    private String mobile;
}