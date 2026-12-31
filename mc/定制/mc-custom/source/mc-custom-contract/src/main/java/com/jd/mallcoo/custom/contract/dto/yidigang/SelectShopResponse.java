package com.jd.mallcoo.custom.contract.dto.yidigang;

import io.swagger.annotations.ApiModelProperty;

/**
 * 电商商户
 */
public class SelectShopResponse {

    //店铺背景图
    @ApiModelProperty(value = "店铺背景图")
    private String bgImage;

    //
    @ApiModelProperty(value = "精选商户标签")
    private boolean selectedShopTag;

    //
    @ApiModelProperty(value = "新店标签")
    private boolean newShopTag;

    //
    @ApiModelProperty(value = "新店推荐标签")
    private boolean recommendedShopTag;

    //region 商户信息
    // 商户ID
    private Long shopID;

    //商户名称
    private String shopName;

    //商户LOGO
    private String shopLogo;

    // 一级业态名称
    private String commercialTypeName;

    // 二级业态名称
    public String subCommercialTypeName;
    //商户 拼音 名称
//    @Field(value = "PinYin")
    private String pinYin;

    //拼音首字母
//    @Field(value = "Initial")
    private String initial;
    //endregion
    //商户 拼音 名称

    public String getBgImage() {
        return bgImage;
    }

    public void setBgImage(String bgImage) {
        this.bgImage = bgImage;
    }

    public Long getShopID() {
        return shopID;
    }

    public void setShopID(Long shopID) {
        this.shopID = shopID;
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

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public boolean isSelectedShopTag() {
        return selectedShopTag;
    }

    public void setSelectedShopTag(boolean selectedShopTag) {
        this.selectedShopTag = selectedShopTag;
    }

    public boolean isNewShopTag() {
        return newShopTag;
    }

    public void setNewShopTag(boolean newShopTag) {
        this.newShopTag = newShopTag;
    }

    public boolean isRecommendedShopTag() {
        return recommendedShopTag;
    }

    public void setRecommendedShopTag(boolean recommendedShopTag) {
        this.recommendedShopTag = recommendedShopTag;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public String getInitial() {
        return initial;
    }

    public void setInitial(String initial) {
        this.initial = initial;
    }
}
