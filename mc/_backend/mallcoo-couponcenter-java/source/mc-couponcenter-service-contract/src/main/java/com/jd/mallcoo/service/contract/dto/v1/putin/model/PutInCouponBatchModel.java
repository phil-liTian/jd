package com.jd.mallcoo.service.contract.dto.v1.putin.model;

import com.jd.mallcoo.service.contract.dto.v1.putin.entity.PutInEntity;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 批量投放的Model
 */
@ApiModel("批量投放的Model")
public class PutInCouponBatchModel {

    @ApiModelProperty(value = "单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID", required = false)
    private Map<String, PutInEntity> ItemResult;

    @ApiModelProperty(value = "失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID", required = false)
    private String FailKey;

    public PutInCouponBatchModel() {
        ItemResult = new HashMap<>();
    }

    public Map<String, PutInEntity> getItemResult() {
        return ItemResult;
    }

    public void setItemResult(Map<String, PutInEntity> ItemResult) {
        this.ItemResult = ItemResult;
    }

    public String getFailKey() {
        return FailKey;
    }

    public void setFailKey(String FailKey) {
        this.FailKey = FailKey;
    }
}
