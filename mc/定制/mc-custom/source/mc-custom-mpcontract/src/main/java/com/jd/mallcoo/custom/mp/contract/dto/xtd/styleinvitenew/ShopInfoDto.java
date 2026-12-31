package com.jd.mallcoo.custom.mp.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-11-22
 */
public class ShopInfoDto {
    //region 商户信息
    /**
     * 商户ID
     */
    @JsonProperty(value = "ShopId")
    private long shopId;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    private String shopName;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    private String shopLogo;

    /**
     * 商户头图
     */
    @JsonProperty(value = "ShopPhoto")
    private String shopPhoto;
    //endregion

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

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }
}
