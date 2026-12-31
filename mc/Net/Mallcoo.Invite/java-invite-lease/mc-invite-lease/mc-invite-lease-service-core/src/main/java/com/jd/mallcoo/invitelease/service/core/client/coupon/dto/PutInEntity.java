package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class PutInEntity {

    // 摘要:
    //     卡券ID
    @JsonProperty("CardVoucherRuleID")
    private long cardVoucherRuleID;
    //
    // 摘要:
    //     投放ID
    @JsonProperty("PutInID")
    private long putInID;
//    //
//    // 摘要:
//    //     券平台类别
//    @JsonProperty("PlatformType")
//    private PlatformType platformType;
//    //
//    // 摘要:
//    //     支持的能力集合
//    @JsonProperty("IncludeSupportList")
//    private List<SupportAbility> includeSupportList;


    public long getCardVoucherRuleID() {
        return cardVoucherRuleID;
    }

    public void setCardVoucherRuleID(long cardVoucherRuleID) {
        this.cardVoucherRuleID = cardVoucherRuleID;
    }

    public long getPutInID() {
        return putInID;
    }

    public void setPutInID(long putInID) {
        this.putInID = putInID;
    }
}
