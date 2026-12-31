package com.jd.paas.custom.mp.contract.response.dto.point;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class IntegralDeductionShopDto {
    /// <summary>
    /// 商户id
    /// </summary>
    @ApiModelProperty(name="id", value = "商户id")
    @JsonProperty("id")
    private long shopId;
    /// <summary>
    /// 商户名称
    /// </summary>
    @ApiModelProperty(name="name", value = "商户名称")
    @JsonProperty("name")
    private String shopName;

    public long getShopId() {
        return shopId;
    }

    public void setShopId(long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}
