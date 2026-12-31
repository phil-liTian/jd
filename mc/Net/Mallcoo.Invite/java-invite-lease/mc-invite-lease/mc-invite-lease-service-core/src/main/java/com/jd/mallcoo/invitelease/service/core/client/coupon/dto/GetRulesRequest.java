package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GetRulesRequest {
    @JsonProperty("MallID")
    private Long mallID ;

    public Long getMallID() {
        return mallID;
    }

    public void setMallID(Long mallID) {
        this.mallID = mallID;
    }

    private long groupID;
    private long shopID;
    private int platformType;
    private String name;
    private String platformRuleNo;
    private int pageSize;
    private int pageIndex;
    private String type;
    private int verification;
    private int cardVoucherRuleStatus;
    private boolean isOnlyValidData;
    private String groupRuleNo;
    private int blevelType;

    public long getGroupID() {
        return groupID;
    }

    public void setGroupID(long groupID) {
        this.groupID = groupID;
    }


    public long getShopID() {
        return shopID;
    }

    public void setShopID(long shopID) {
        this.shopID = shopID;
    }

    public int getPlatformType() {
        return platformType;
    }

    public void setPlatformType(int platformType) {
        this.platformType = platformType;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getPlatformRuleNo() {
        return platformRuleNo;
    }

    public void setPlatformRuleNo(String platformRuleNo) {
        this.platformRuleNo = platformRuleNo;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public int getVerification() {
        return verification;
    }

    public void setVerification(int verification) {
        this.verification = verification;
    }

    public int getCardVoucherRuleStatus() {
        return cardVoucherRuleStatus;
    }

    public void setCardVoucherRuleStatus(int cardVoucherRuleStatus) {
        this.cardVoucherRuleStatus = cardVoucherRuleStatus;
    }

    public boolean isOnlyValidData() {
        return isOnlyValidData;
    }

    public void setOnlyValidData(boolean onlyValidData) {
        isOnlyValidData = onlyValidData;
    }

    public String getGroupRuleNo() {
        return groupRuleNo;
    }

    public void setGroupRuleNo(String groupRuleNo) {
        this.groupRuleNo = groupRuleNo;
    }

    public int getBlevelType() {
        return blevelType;
    }

    public void setBlevelType(int blevelType) {
        this.blevelType = blevelType;
    }
}
