package com.jd.mallcoo.open.api.web.model.coupon.model;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 通过券码获取该券的详细信息
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetByVCodeModel {
    private Long couponID;
    private String vCode;
    private String couponRuleNo;
    private Integer couponType;
    private String name;
    private String subTitle;
    private String desc;
    private Double deductible;
    private Double discountAmount;
    private Double reduceMoney;
    private Double insteadMoney;
    private Date enableTime;
    private Date overdueTime;
    private Date useTime;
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
}
