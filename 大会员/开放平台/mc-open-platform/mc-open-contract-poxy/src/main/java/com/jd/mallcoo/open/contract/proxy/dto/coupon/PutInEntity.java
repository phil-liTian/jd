package com.jd.mallcoo.open.contract.proxy.dto.coupon;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * 卡券投放
 */
public class PutInEntity {
    /**
     * 卡券ID
     */
    @JsonProperty("CardVoucherRuleID")
    private Long cardVoucherRuleID;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    private Long putInID;

    /**
     * 券平台类别
     */
    @JsonProperty("PlatformType")
    private Integer platformType;

    /**
     * 支持的能力集合
     */
    @JsonProperty("IncludeSupportList")
    private List<Integer> includeSupportList;

    public Long getCardVoucherRuleID() {
        return cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(Long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public Long getPutInID() {
        return putInID;
    }

    public void setPutInID(Long putInID) {
        this.putInID = putInID;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }

    public List<Integer> getIncludeSupportList() {
        return includeSupportList;
    }

    public void setIncludeSupportList(List<Integer> includeSupportList) {
        this.includeSupportList = includeSupportList;
    }
}
