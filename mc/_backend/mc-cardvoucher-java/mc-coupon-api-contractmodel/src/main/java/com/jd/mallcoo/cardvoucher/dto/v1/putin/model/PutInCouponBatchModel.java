package com.jd.mallcoo.cardvoucher.dto.v1.putin.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.HashMap;
import java.util.Map;

/**
 * 批量投放的Model
 */
@Data
@Schema(description = "批量投放的Model")
public class PutInCouponBatchModel {

    /**
     * 单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("ItemResult")
    @Schema(description = "单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID")
    private Map<String, PutInEntity> itemResult;

    /**
     * 失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID
     */
    @JsonProperty("FailKey")
    @Schema(description = "失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID")
    private String failKey;

    /**
     * 构造函数
     */
    public PutInCouponBatchModel() {
        this.itemResult = new HashMap<>();
    }
}
