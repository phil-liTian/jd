package com.jd.mallcoo.custom.contract.request.henglong;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;

import java.util.List;

public class GetMyCouponCountRequest extends BaseUserIdRequest {

    private Integer verification;

    private Integer searchType;

    private Long shopID;

    private List<Long> shopIDList;

    private List<Integer> platformTypeList;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public Integer getVerification() {
        return verification;
    }

    public void setVerification(Integer verification) {
        this.verification = verification;
    }

    public Integer getSearchType() {
        return searchType;
    }

    public void setSearchType(Integer searchType) {
        this.searchType = searchType;
    }

    public List<Long> getShopIDList() {
        return shopIDList;
    }

    public void setShopIDList(List<Long> shopIDList) {
        this.shopIDList = shopIDList;
    }

    public List<Integer> getPlatformTypeList() {
        return platformTypeList;
    }

    public void setPlatformTypeList(List<Integer> platformTypeList) {
        this.platformTypeList = platformTypeList;
    }
}
