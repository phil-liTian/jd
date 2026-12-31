package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

public class ExternalLinkListRequest extends BasePageRequest {
    /**
     * 类型
     * 1:商户跳转链接
     * 2:公共跳转链接
     */
    @JsonProperty(value = "Type")
    private Integer type;
    /**
     * 商户名称（模糊查询）
     */
    @JsonProperty(value = "ShopName")
    private String shopName;

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }
}
