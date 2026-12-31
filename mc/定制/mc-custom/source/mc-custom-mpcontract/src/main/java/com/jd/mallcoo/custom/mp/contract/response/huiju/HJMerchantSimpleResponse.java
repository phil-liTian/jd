package com.jd.mallcoo.custom.mp.contract.response.huiju;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户简要信息响应 DTO
 * 仅包含商户ID和名称
 */
@ApiModel("商户简要信息")
public class HJMerchantSimpleResponse {

    @ApiModelProperty(value = "商户ID")
    private Long shopID;

    @ApiModelProperty(value = "商户名称")
    private String shopName;

    public HJMerchantSimpleResponse() {
    }

    public HJMerchantSimpleResponse(Long shopID, String shopName) {
        this.shopID = shopID;
        this.shopName = shopName;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}