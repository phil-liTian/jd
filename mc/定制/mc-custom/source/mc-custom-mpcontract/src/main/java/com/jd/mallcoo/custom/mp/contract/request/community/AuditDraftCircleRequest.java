package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import com.jd.mallcoo.custom.mp.contract.base.UpdateStatusRequest;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopInfoDto;

public class AuditDraftCircleRequest extends UpdateStatusRequest {
    /**
     * 商户信息
     */
    @JsonProperty(value = "ShopInfo")
    private ShopInfoDto shopInfo;

    public ShopInfoDto getShopInfo() {
        return shopInfo;
    }

    public void setShopInfo(ShopInfoDto shopInfo) {
        this.shopInfo = shopInfo;
    }
}
