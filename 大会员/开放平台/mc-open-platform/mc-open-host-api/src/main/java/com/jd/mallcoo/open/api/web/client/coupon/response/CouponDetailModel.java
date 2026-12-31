package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 券详情模型
 */
@Data
public class CouponDetailModel {
    private Long couponID;
    private String vCode;
    private String couponRuleNo;
    private Integer type;
    private String name;
    private String subtitle;
    private String desc;
    private Double deductible;
    private Double discountAmount;
    private Double reduceMoney;
    private Double insteadMoney;
    private Date enableTime;
    private Date overdueTime;
    private Date insteadTime;
    private Date operatorTime;
    private Integer useState;
    private Integer showType;
    private Integer verification;
    private Boolean isPwdForVerify;
    private String useDesc;
    private String operationTips;
    private String consumerHotline;
    private String exchangeInfo;
    private String youHuiInfo;
    private String partTimeList;
    private Double subsidy;
    private Double singleCosts;
    private List<DailyPartTime> dptList;
    private List<JoinShop> joinShopList;
}