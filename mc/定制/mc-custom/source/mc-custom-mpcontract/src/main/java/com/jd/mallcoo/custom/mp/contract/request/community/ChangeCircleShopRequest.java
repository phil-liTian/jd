package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.community.ShopInfoDto;
import io.swagger.annotations.ApiModelProperty;

public class ChangeCircleShopRequest extends BaseMallIDRequest {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID", name = "ID")
    @JsonProperty("ID")
    private Long id;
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

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }
}
