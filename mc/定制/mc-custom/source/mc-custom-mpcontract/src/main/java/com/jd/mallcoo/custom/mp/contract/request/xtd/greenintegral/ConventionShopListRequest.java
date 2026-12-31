package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-08-18
 */
public class ConventionShopListRequest extends BasePageRequest {
    /**
     * 业态
     */
    @JsonProperty("TypeId")
    private Long typeId;
    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    private String shopName;
    /**
     * 状态
     */
    @JsonProperty("Status")
    private Integer status;

    public Long getTypeId() {
        return typeId;
    }

    public void setTypeId(Long typeId) {
        this.typeId = typeId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
