package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;


import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 公约商户
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class BaseGreenConventionShopDto {
    /**
     * ID
     */
    @ApiModelProperty(value = "ID",name = "Id")
    @JsonProperty(value = "Id")
    private long id;
    /**
     * 商户名称
     */
    @JsonProperty(value = "ShopName")
    @ApiModelProperty(value = "商户名称",name = "ShopName")
    private String shopName;

    /**
     * 业态ID
     */
    @JsonProperty(value = "CommercialTypeID")
    @ApiModelProperty(value = "业态ID",name = "CommercialTypeID")
    private Long commercialTypeID;
    /**
     * 业态名称
     */
    @JsonProperty(value = "CommercialTypeName")
    @ApiModelProperty(value = "业态名称",name = "CommercialTypeName")
    private String commercialTypeName;
    /**
     * 商户logo
     */
    @JsonProperty(value = "ShopLogo")
    @ApiModelProperty(value = "商户logo",name = "ShopLogo")
    private String shopLogo;
    /**
     * 商户图片
     */
    @JsonProperty(value = "ShopPhoto")
    @ApiModelProperty(value = "商户图片",name = "ShopPhoto")
    private String shopPhoto;

    public String getShopPhoto() {
        return shopPhoto;
    }

    public void setShopPhoto(String shopPhoto) {
        this.shopPhoto = shopPhoto;
    }
    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public Long getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Long commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getShopLogo() {
        return shopLogo;
    }

    public void setShopLogo(String shopLogo) {
        this.shopLogo = shopLogo;
    }
}
