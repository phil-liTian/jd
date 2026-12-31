package com.jd.paas.custom.mp.contract.request.point;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.request.xadyc.BasePageRequest;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

public class IntegralDeductionRecordRequest extends BasePageRequest {

    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;

    /**
     * 抵扣规则ID
     */
    private Integer ruleID;
    private String ruleName;

    public String getRuleName() {
        return ruleName;
    }

    public void setRuleName(String ruleName) {
        this.ruleName = ruleName;
    }

    /**
     * 会员卡级ID
     */
    private Integer mallCardTypeID;
    /**
     * 手机号
     */
    private String mobile;

    private String cardNo;

    private Integer status;

    /**
     * 商户ID
     */
    private Long shopID;

    private String shopName;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }



    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getRuleID() {
        return ruleID;
    }

    public void setRuleID(Integer ruleID) {
        this.ruleID = ruleID;
    }

    public Integer getMallCardTypeID() {
        return mallCardTypeID;
    }

    public void setMallCardTypeID(Integer mallCardTypeID) {
        this.mallCardTypeID = mallCardTypeID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getCardNo() {
        return cardNo;
    }

    public void setCardNo(String cardNo) {
        this.cardNo = cardNo;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

}
