package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.dto.gh.ShopInfoDto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-11-14
 */
public class BatchAddShopRequest extends BaseMallIDRequest {

    @JsonProperty("ShopList")
    private List<ShopInfoDto> shopList;

    public List<ShopInfoDto> getShopList() {
        return shopList;
    }

    public void setShopList(List<ShopInfoDto> shopList) {
        this.shopList = shopList;
    }
}
