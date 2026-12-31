package com.jd.mallcoo.custom.contract.request.xtd.shop;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商户额外字段详情查询请求（C端）
 * 通过 ShopID + MallID 查询
 */
public class ShopExtraFieldGetRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "商户ID（上游 ShopID）", required = true)
    private Long shopID;

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
    }
}