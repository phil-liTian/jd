package com.jd.mallcoo.custom.mp.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户额外字段列表DTO
 */
public class ShopExtraFieldDto {

    @JsonProperty("Id")
    private long id;

    /**
     * 商户ID
     */
    @JsonProperty("ShopID")
    private Long shopId;

    /**
     * 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
     */
    @JsonProperty("ShopType")
    private Integer shopType;

    /**
     * 商户编号（外部ID）
     */
    @JsonProperty("ShopCode")
    private String shopCode;

    /**
     * 商户名称
     */
    @JsonProperty("ShopName")
    private String shopName;

    /**
     * 一级业态名称
     */
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;

    /**
     * 二级业态名称
     */
    @JsonProperty("SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 楼层名称
     */
    @JsonProperty("FloorName")
    private String floorName;

    /**
     * 商区名称
     */
    @JsonProperty("BlockName")
    private String blockName;

    /**
     * 特色服务/标签列表
     */
    @JsonProperty("TagList")
    private List<String> tagList;

    /**
     * 开业时间
     */
    @JsonProperty("OpeningTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime openingTime;

    /**
     * 操作时间
     */
    @JsonProperty("UpdateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime updateTime;

    /**
     * 操作人
     */
    @JsonProperty("Updator")
    private String updator;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createTime;

    // ==================== 非标准定制字段（编辑用） ====================

    /**
     * 品牌配置banner图片列表
     */
    @JsonProperty("BrandBannerImages")
    private List<String> brandBannerImages;

    /**
     * 品牌简介
     */
    @JsonProperty("BrandIntroduction")
    private String brandIntroduction;

    /**
     * 是否含包厢预定
     */
    @JsonProperty("HasPrivateRoom")
    private Boolean hasPrivateRoom;

    /**
     * 企业微信二维码URL
     */
    @JsonProperty("WechatQrCodeUrl")
    private String wechatQrCodeUrl;

    /**
     * 餐饮标签列表
     */
    @JsonProperty("CateringTags")
    private List<String> cateringTags;

    /**
     * 推荐菜列表
     */
    @JsonProperty("RecommendDishes")
    private List<RecommendDishDto> recommendDishes;

    /**
     * 菜单图片列表
     */
    @JsonProperty("MenuImages")
    private List<String> menuImages;

    // ==================== Getter/Setter ====================

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public String getFloorName() {
        return floorName;
    }

    public void setFloorName(String floorName) {
        this.floorName = floorName;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public List<String> getTagList() {
        return tagList;
    }

    public void setTagList(List<String> tagList) {
        this.tagList = tagList;
    }

    public LocalDateTime getOpeningTime() {
        return openingTime;
    }

    public void setOpeningTime(LocalDateTime openingTime) {
        this.openingTime = openingTime;
    }

    public LocalDateTime getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(LocalDateTime updateTime) {
        this.updateTime = updateTime;
    }

    public String getUpdator() {
        return updator;
    }

    public void setUpdator(String updator) {
        this.updator = updator;
    }

    public LocalDateTime getCreateTime() {
        return createTime;
    }

    public void setCreateTime(LocalDateTime createTime) {
        this.createTime = createTime;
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