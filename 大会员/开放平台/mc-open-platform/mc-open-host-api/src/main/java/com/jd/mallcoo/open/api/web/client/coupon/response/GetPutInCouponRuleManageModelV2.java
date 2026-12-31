package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 获取券投放规则管理信息模型V2
 */
@Data
public class GetPutInCouponRuleManageModelV2 {
    private String mallLogo;
    private String mallName;
    private String picmID;
    private Integer storeCount;
    private Integer storeOverCount;
    private Integer epMaxGet;
    private Boolean isEPMaxGetInfinite;
    private Integer edMaxGet;
    private Boolean isEDMaxGetInfinite;
    private Integer edMaxGetOverplus;
    private Integer epedMaxGet;
    private Boolean isEPEDMaxGetInfinite;
    private String ruleNo;
    private String name;
    private String subtitle;
    private Double singleCosts;
    private Double subsidy;
    private Integer type;
    private Double reduceMoney;
    private Double deductible;
    private Double discountAmount;
    private Double insteadMoney;
    private Long insteadTime;
    private String desc;
    private String consumerHotline;
    private Integer indateType;
    private String indateDesc;
    private Date fixedDateBegin;
    private Date fixedDateEnd;
    private Integer delayEffectiveDays;
    private String delayEffectiveTime;
    private Integer effectiveDays;
    private String effectiveTime;
    private Integer dateCycleType;
    private List<Integer> partTimeList;
    private Integer verification;
    private List<JoinShopItem> joinShopList;
    private String exchangeInfo;
    private String youHuiInfo;
    private List<DailyPartTimeItem> dptList;
    private String useDesc;
}