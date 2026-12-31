package com.jd.mallcoo.custom.contract.request.xtd;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-08-22
 */
public class GreenConventionShopListRequest extends BasePageRequest {
    /**
     * 商户名称
     */
    @ApiModelProperty(value = "商户名称",name = "ShopName")
    @JsonProperty("ShopName")
    private String shopName;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }
}
