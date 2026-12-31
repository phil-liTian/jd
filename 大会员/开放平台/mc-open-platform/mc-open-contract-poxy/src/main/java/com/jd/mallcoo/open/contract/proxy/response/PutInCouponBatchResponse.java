package com.jd.mallcoo.open.contract.proxy.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.open.contract.proxy.dto.coupon.PutInEntity;

import java.util.Map;

/**
 * 批量投放的Model
 */
public class PutInCouponBatchResponse {

    /**
     * 单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("ItemResult")
    private Map<String, PutInEntity> itemResult;

    /**
     * 失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("FailKey")
    private String failKey;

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
