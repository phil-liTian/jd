package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.Map;

public class PutInCouponBatchModel {

    //
    // 摘要:
    //     单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
    @JsonProperty("ItemResult")
    private Map<String, PutInEntity> itemResult;// { get; set; }
    //
    // 摘要:
    //     失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
    @JsonProperty("FailKey")
    private String failKey;//{ get; set; }

    public Map<String, PutInEntity> getItemResult() {
        return itemResult;
    }

    public void setItemResult(Map<String, PutInEntity> itemResult) {
        this.itemResult = itemResult;
    }

    public String getFailKey() {
        return failKey;
    }

    public void setFailKey(String failKey) {
        this.failKey = failKey;
    }
}
