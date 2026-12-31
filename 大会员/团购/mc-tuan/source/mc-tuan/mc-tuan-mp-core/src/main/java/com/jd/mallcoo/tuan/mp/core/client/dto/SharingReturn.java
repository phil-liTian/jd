package com.jd.mallcoo.tuan.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.math.BigDecimal;

/**
 * 分账退回数据
 */
public class SharingReturn {

    @Schema(description = "商户Id，提供更快捷的账号选择方式，这个账号的优先级比mchid的优先级高，只有当这个只传入0的时候，才会去mchid")
    @JsonProperty("ShopId")
    private long shopId;

    @Schema(description = "商户商户号ID")
    @JsonProperty("MchId")
    private String mchId;

    @Schema(description = "回退金额")
    @JsonProperty("ReturnAmount")
    private BigDecimal returnAmount;

    @Schema(description = "回退描述")
    @JsonProperty("Description")
    private String description;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getMchId() {
        return mchId;
    }

    public void setMchId(String mchId) {
        this.mchId = mchId;
    }

    public BigDecimal getReturnAmount() {
        return returnAmount;
    }

    public void setReturnAmount(BigDecimal returnAmount) {
        this.returnAmount = returnAmount;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }
}