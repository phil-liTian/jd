package com.jd.mallcoo.service.inner.contract.v1.put.model;

import java.util.HashMap;
import java.util.Map;

import com.jd.mallcoo.service.inner.contract.v1.put.entity.InnerPutIn_Out;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 内部投放优惠券批次模型
 */
@ApiModel("内部投放优惠券批次模型")
public class InnerPutInCouponBatchModel {

    @ApiModelProperty(value = "单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID", required = false)
    private Map<String, InnerPutIn_Out> ItemResult;

    @ApiModelProperty(value = "失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID", required = false)
    private String FailKey;

    /**
     * 构造函数
     */
    public InnerPutInCouponBatchModel() {
        ItemResult = new HashMap<>();
    }

    public Map<String, InnerPutIn_Out> getItemResult() {
        return ItemResult;
    }

    public void setItemResult(Map<String, InnerPutIn_Out> ItemResult) {
        this.ItemResult = ItemResult;
    }

    public String getFailKey() {
        return FailKey;
    }

    public void setFailKey(String FailKey) {
        this.FailKey = FailKey;
    }
}
