package com.jd.mallcoo.custom.contract.request.xinghe;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-10-25
 */
public class ShopTuanListRequest  extends BaseMallIDRequest {

    /**
     * 商户ID 列表
     */
    @JsonProperty("ShopIds")
    private List<Long>  shopIds;
    /**
     * 不使用缓存
     */
    @JsonProperty("NotUseCache")
    private Boolean notUseCache;

    public Boolean getNotUseCache() {
        return notUseCache;
    }

    public void setNotUseCache(Boolean notUseCache) {
        this.notUseCache = notUseCache;
    }

    public List<Long> getShopIds() {
        return shopIds;
    }

    public void setShopIds(List<Long> shopIds) {
        this.shopIds = shopIds;
    }
}
