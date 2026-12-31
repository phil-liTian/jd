package com.jd.mallcoo.custom.mp.contract.request.xtd.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.xtd.shop.RecommendDishDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户额外字段编辑请求（仅编辑非标准字段）
 */
public class UpdateShopExtraFieldRequest extends BaseMallIDRequest {

    /**
     * 记录ID
     */
    @JsonProperty("Id")
    @ApiModelProperty(value = "记录ID")
    private long id;

    /**
     * 开业时间
     */
    @JsonProperty("OpeningTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @ApiModelProperty(value = "开业时间")
    private LocalDateTime openingTime;

    /**
     * 品牌配置banner图片列表（非餐饮，最多10张）
     */
    @JsonProperty("BrandBannerImages")
    @ApiModelProperty(value = "品牌配置banner图片列表")
    private List<String> brandBannerImages;

    /**
     * 品牌简介（不超过200字）
     */
    @JsonProperty("BrandIntroduction")
    @ApiModelProperty(value = "品牌简介")
    private String brandIntroduction;

    /**
     * 是否含包厢预定（餐饮商户定制）
     */
    @JsonProperty("HasPrivateRoom")
    @ApiModelProperty(value = "是否含包厢预定")
    private Boolean hasPrivateRoom;

    /**
     * 企业微信二维码图片URL
     */
    @JsonProperty("WechatQrCodeUrl")
    @ApiModelProperty(value = "企业微信二维码URL")
    private String wechatQrCodeUrl;

    /**
     * 餐饮标签列表
     */
    @JsonProperty("CateringTags")
    @ApiModelProperty(value = "餐饮标签列表")
    private List<String> cateringTags;

    /**
     * 推荐菜列表
     */
    @JsonProperty("RecommendDishes")
    @ApiModelProperty(value = "推荐菜列表")
    private List<RecommendDishDto> recommendDishes;

    /**
     * 菜单图片列表（最多10张）
     */
    @JsonProperty("MenuImages")
    @ApiModelProperty(value = "菜单图片列表")
    private List<String> menuImages;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public LocalDateTime getOpeningTime() {
        return openingTime;
    }

    public void setOpeningTime(LocalDateTime openingTime) {
        this.openingTime = openingTime;
    }

    public List<String> getBrandBannerImages() {
        return brandBannerImages;
    }

    public void setBrandBannerImages(List<String> brandBannerImages) {
        this.brandBannerImages = brandBannerImages;
    }

    public String getBrandIntroduction() {
        return brandIntroduction;
    }

    public void setBrandIntroduction(String brandIntroduction) {
        this.brandIntroduction = brandIntroduction;
    }

    public Boolean getHasPrivateRoom() {
        return hasPrivateRoom;
    }

    public void setHasPrivateRoom(Boolean hasPrivateRoom) {
        this.hasPrivateRoom = hasPrivateRoom;
    }

    public String getWechatQrCodeUrl() {
        return wechatQrCodeUrl;
    }

    public void setWechatQrCodeUrl(String wechatQrCodeUrl) {
        this.wechatQrCodeUrl = wechatQrCodeUrl;
    }

    public List<String> getCateringTags() {
        return cateringTags;
    }

    public void setCateringTags(List<String> cateringTags) {
        this.cateringTags = cateringTags;
    }

    public List<RecommendDishDto> getRecommendDishes() {
        return recommendDishes;
    }

    public void setRecommendDishes(List<RecommendDishDto> recommendDishes) {
        this.recommendDishes = recommendDishes;
    }

    public List<String> getMenuImages() {
        return menuImages;
    }

    public void setMenuImages(List<String> menuImages) {
        this.menuImages = menuImages;
    }
}