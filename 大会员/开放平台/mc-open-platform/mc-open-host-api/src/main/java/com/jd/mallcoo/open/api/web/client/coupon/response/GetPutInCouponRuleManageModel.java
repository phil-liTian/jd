package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.Date;
import java.util.List;

/**
 * 获取券投放规则管理信息模型
 */
@Data
public class GetPutInCouponRuleManageModel {
    private Long mallID;
    private String mallName;
    private String picmID;
    private Integer storeCount;
    private Integer storeOverGount;
    private Integer epMaxGet;
    private Boolean isEPMaxGetInfinite;
    private Integer edMaxGet;
    private Boolean isEDMaxGetInfinite;
    private Integer edMaxGetOverplus;
    private String couponRuleNo;
    private String couponName;
    private String couponSubtitle;
    private Integer couponType;
    private String couponDesc;
    private String consumerHotline;
    private Boolean isFixedDate;
    private Date fixedDateBegin;
    private Date fixedDateEnd;
    private Integer delayEffectiveDays;
    private String delayEffectiveTime;
    private Integer effectiveDays;
    private String effectiveTime;
    private List<Integer> partTimeList;
    private Integer verification;
    private Boolean isPwdForVerify;
    private Integer showType;
    private String operationTips;
    private String useDesc;
    private List<JoinShopItem> joinShopList;
    private List<DailyPartTimeItem> dptList;
}