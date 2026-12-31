package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;

/**
 * @author liuxiaoqing45
 * @date 2022-08-15
 */
public class UpdateGreenConventionShopRequest extends BaseMallIDRequest
{
    /**
     * id
     */
    @JsonProperty(value = "ID")
    private long id;
    /**
     * 介绍
     */
    @JsonProperty(value = "Introduce")
    private String introduce;
    /**
     * 权重
     */
    @JsonProperty(value = "Rank")
    private long rank;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    private String shopLogo;
    /**
     * 商户图片
     */
    @JsonProperty(value = "ShopPhoto")
    private String shopPhoto;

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

    public long getRank() {
        return rank;
    }

    public void setRank(long rank) {
        this.rank = rank;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getIntroduce() {
        return introduce;
    }

    public void setIntroduce(String introduce) {
        this.introduce = introduce;
    }
}
