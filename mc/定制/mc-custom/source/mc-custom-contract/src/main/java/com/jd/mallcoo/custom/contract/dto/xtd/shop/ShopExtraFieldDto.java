package com.jd.mallcoo.custom.contract.dto.xtd.shop;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户额外字段DTO（C端）
 */
@ApiModel("商户额外字段详情")
public class ShopExtraFieldDto {

    @ApiModelProperty("业务主键ID")
    @JsonProperty("Id")
    private long id;

    @ApiModelProperty("商户ID")
    @JsonProperty("ShopID")
    private Long shopId;

    @ApiModelProperty("商户类型：1普通,2餐饮,3影院,4KTV,5冰场")
    @JsonProperty("ShopType")
    private Integer shopType;

    @ApiModelProperty("商户编号")
    @JsonProperty("ShopCode")
    private String shopCode;

    @ApiModelProperty("商户名称")
    @JsonProperty("ShopName")
    private String shopName;

    @ApiModelProperty("一级业态ID")
    @JsonProperty("CommercialTypeID")
    private Long commercialTypeId;

    @ApiModelProperty("一级业态名称")
    @JsonProperty("CommercialTypeName")
    private String commercialTypeName;

    @ApiModelProperty("二级业态ID")
    @JsonProperty("SubCommercialTypeID")
    private Long subCommercialTypeId;

    @ApiModelProperty("二级业态名称")
    @JsonProperty("SubCommercialTypeName")
    private String subCommercialTypeName;

    @ApiModelProperty("商区名称")
    @JsonProperty("BlockName")
    private String blockName;

    @ApiModelProperty("地址")
    @JsonProperty("Address")
    private String address;

    @ApiModelProperty("营业时间")
    @JsonProperty("BusinessHours")
    private String businessHours;

    @ApiModelProperty("联系电话")
    @JsonProperty("Phone")
    private String phone;

    @ApiModelProperty("特色服务/标签列表")
    @JsonProperty("TagList")
    private List<String> tagList;

    @ApiModelProperty("商户头图列表")
    @JsonProperty("PhotoList")
    private List<String> photoList;

    @ApiModelProperty("商户简介")
    @JsonProperty("Desc")
    private String desc;

    @ApiModelProperty("开业时间")
    @JsonProperty("OpeningTime")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime openingTime;

    @ApiModelProperty("品牌配置banner图片列表")
    @JsonProperty("BrandBannerImages")
    private List<String> brandBannerImages;

    @ApiModelProperty("品牌简介")
    @JsonProperty("BrandIntroduction")
    private String brandIntroduction;

    @ApiModelProperty("是否含包厢预定")
    @JsonProperty("HasPrivateRoom")
    private Boolean hasPrivateRoom;

    @ApiModelProperty("企业微信二维码URL")
    @JsonProperty("WechatQrCodeUrl")
    private String wechatQrCodeUrl;

    @ApiModelProperty("餐饮标签列表")
    @JsonProperty("CateringTags")
    private List<String> cateringTags;

    @ApiModelProperty("推荐菜列表")
    @JsonProperty("RecommendDishes")
    private List<RecommendDishDto> recommendDishes;

    @ApiModelProperty("菜单图片列表")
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

    public Long getCommercialTypeId() {
        return commercialTypeId;
    }

    public void setCommercialTypeId(Long commercialTypeId) {
        this.commercialTypeId = commercialTypeId;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Long getSubCommercialTypeId() {
        return subCommercialTypeId;
    }

    public void setSubCommercialTypeId(Long subCommercialTypeId) {
        this.subCommercialTypeId = subCommercialTypeId;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }

    public String getBusinessHours() {
        return businessHours;
    }

    public void setBusinessHours(String businessHours) {
        this.businessHours = businessHours;
    }

    public String getPhone() {
        return phone;
    }

    public void setPhone(String phone) {
        this.phone = phone;
    }

    public List<String> getTagList() {
        return tagList;
    }

    public void setTagList(List<String> tagList) {
        this.tagList = tagList;
    }

    public List<String> getPhotoList() {
        return photoList;
    }

    public void setPhotoList(List<String> photoList) {
        this.photoList = photoList;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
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