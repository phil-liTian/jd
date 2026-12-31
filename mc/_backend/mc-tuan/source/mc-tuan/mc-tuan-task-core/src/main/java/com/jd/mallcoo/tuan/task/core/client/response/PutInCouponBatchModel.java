package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.task.core.client.dto.PutInEntity;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.HashMap;
import java.util.Map;

@Data
public class PutInCouponBatchModel {

    @Schema(description = "单个券的操作结果,只有在操作成功的时候有值，key为ThirdPartyID+ThirdPartyItemID")
    @JsonProperty("ItemResult")
    private Map<String, PutInEntity> itemResult;

    @Schema(description = "失败的key，只有在失败的时候有值，表示失败的，ThirdPartyID+ThirdPartyItemID")
    @JsonProperty("FailKey")
    private String failKey;

    public PutInCouponBatchModel() {
        itemResult = new HashMap<>();
    }
}