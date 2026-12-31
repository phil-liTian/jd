package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.shop;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 商户额外字段
 * 存储商户定制化扩展信息，包含冗余标准字段用于搜索查询，以及非标准定制字段
 */
@Document(collection = "XTDShopExtraField")
public class ShopExtraField extends BaseMallIdEntity {

    // ==================== 冗余标准字段（用于搜索查询） ====================

    /**
     * 商户ID
     */
    @Field(value = "ShopID")
    private Long shopId;

    /**
     * 商户名称
     */
    @Field(value = "ShopName")
    private String shopName;

    /**
     * 商户编号（外部ID）
     */
    @Field(value = "ShopCode")
    private String shopCode;

    /**
     * 拼音
     */
    @Field(value = "PinYin")
    private String pinYin;

    /**
     * 商户Logo
     */
    @Field(value = "Logo")
    private String logo;

    /**
     * 街区ID
     */
    @Field(value = "BlockID")
    private Integer blockID;

    /**
     * 街区名称
     */
    @Field(value = "BlockName")
    private String blockName;

    /**
     * 商户楼层铺位号列表
     */
    @Field(value = "ShopFloorList")
    private List<ShopFloor> shopFloorList;

    /**
     * 地址
     */
    @Field(value = "Address")
    private String address;

    /**
     * 营业时间
     */
    @Field(value = "BusinessHours")
    private String businessHours;

    /**
     * 联系电话
     */
    @Field(value = "Phone")
    private String phone;

    /**
     * 特色服务/标签列表
     */
    @Field(value = "TagList")
    private List<String> tagList;

    /**
     * 商户头图列表（最多10张，可轮播）
     */
    @Field(value = "PhotoList")
    private List<String> photoList;

    /**
     * 商户头图列表（来自上游 Photos 字段，用于展示轮播）
     */
    @Field(value = "Photos")
    private List<String> photos;

    /**
     * 排序权重（来自上游 Rank 字段，值越大越靠前）
     */
    @Field(value = "Rank")
    private Integer rank;

    /**
     * 商户简介
     */
    @Field(value = "Desc")
    private String desc;

    /**
     * 一级业态ID
     */
    @Field(value = "CommercialTypeID")
    private Integer commercialTypeID;

    /**
     * 一级业态名称
     */
    @Field(value = "CommercialTypeName")
    private String commercialTypeName;

    /**
     * 二级业态ID
     */
    @Field(value = "SubCommercialTypeID")
    private Integer subCommercialTypeID;

    /**
     * 二级业态名称
     */
    @Field(value = "SubCommercialTypeName")
    private String subCommercialTypeName;

    /**
     * 是否有礼品
     */
    @Field(value = "HasGift")
    private Boolean hasGift;

    /**
     * 是否有优惠
     */
    @Field(value = "HasPromotion")
    private Boolean hasPromotion;

    /**
     * 是否有活动
     */
    @Field(value = "HasActivity")
    private Boolean hasActivity;

    /**
     * 是否有团购
     */
    @Field(value = "HasGroupon")
    private Boolean hasGroupon;

    /**
     * 是否含优惠（HasGift/HasPromotion/HasActivity/HasGroupon 任一为 true 即 true，冗余字段用于排序）
     */
    @Field(value = "HasDiscount")
    private Boolean hasDiscount;

    /**
     * 商户类型：1普通,2餐饮,3影院,4KTV,5冰场
     */
    @Field(value = "ShopType")
    private Integer shopType;

    /**
     * 同步批次标记（sync 开始前给本商场未删除商户打本次批次号，upsert 时清空；循环结束后仍带该批号的即为上游已缺失，软删除）
     */
    @Field(value = "SyncBatch")
    private Long syncBatch;

    // ==================== 非标准定制字段 ====================

    /**
     * 开业时间（新增字段，格式：yyyy-MM-dd HH:mm:ss）
     */
    @Field(value = "OpeningTime")
    private LocalDateTime openingTime;

    /**
     * 品牌配置banner图片列表（非餐饮商户定制功能，最多10张）
     */
    @Field(value = "BrandBannerImages")
    private List<String> brandBannerImages;

    /**
     * 品牌简介（不超过200字）
     */
    @Field(value = "BrandIntroduction")
    private String brandIntroduction;

    /**
     * 是否含包厢预定（餐饮商户定制）：true-有，false-无
     */
    @Field(value = "HasPrivateRoom")
    private Boolean hasPrivateRoom;

    /**
     * 企业微信二维码图片URL（选择有包厢时上传）
     */
    @Field(value = "WechatQrCodeUrl")
    private String wechatQrCodeUrl;

    /**
     * 餐饮标签列表（餐饮特有标签，对应C端黑珍珠餐厅标签）
     */
    @Field(value = "CateringTags")
    private List<String> cateringTags;

    /**
     * 推荐菜列表（餐饮商户定制功能）
     */
    @Field(value = "RecommendDishes")
    private List<RecommendDish> recommendDishes;

    /**
     * 菜单图片列表（餐饮商户定制，最多10张）
     */
    @Field(value = "MenuImages")
    private List<String> menuImages;

    // ==================== Getter/Setter ====================

    public Long getShopId() {
        return shopId;
    }

    public void setShopId(Long shopId) {
        this.shopId = shopId;
    }

    public String getShopName() {
        return shopName;
    }

    public void setShopName(String shopName) {
        this.shopName = shopName;
    }

    public String getShopCode() {
        return shopCode;
    }

    public void setShopCode(String shopCode) {
        this.shopCode = shopCode;
    }

    public String getPinYin() {
        return pinYin;
    }

    public void setPinYin(String pinYin) {
        this.pinYin = pinYin;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public Integer getBlockID() {
        return blockID;
    }

    public void setBlockID(Integer blockID) {
        this.blockID = blockID;
    }

    public String getBlockName() {
        return blockName;
    }

    public void setBlockName(String blockName) {
        this.blockName = blockName;
    }

    public List<ShopFloor> getShopFloorList() {
        return shopFloorList;
    }

    public void setShopFloorList(List<ShopFloor> shopFloorList) {
        this.shopFloorList = shopFloorList;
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

    public List<String> getPhotos() {
        return photos;
    }

    public void setPhotos(List<String> photos) {
        this.photos = photos;
    }

    public Integer getRank() {
        return rank;
    }

    public void setRank(Integer rank) {
        this.rank = rank;
    }

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public Integer getCommercialTypeID() {
        return commercialTypeID;
    }

    public void setCommercialTypeID(Integer commercialTypeID) {
        this.commercialTypeID = commercialTypeID;
    }

    public String getCommercialTypeName() {
        return commercialTypeName;
    }

    public void setCommercialTypeName(String commercialTypeName) {
        this.commercialTypeName = commercialTypeName;
    }

    public Integer getSubCommercialTypeID() {
        return subCommercialTypeID;
    }

    public void setSubCommercialTypeID(Integer subCommercialTypeID) {
        this.subCommercialTypeID = subCommercialTypeID;
    }

    public String getSubCommercialTypeName() {
        return subCommercialTypeName;
    }

    public void setSubCommercialTypeName(String subCommercialTypeName) {
        this.subCommercialTypeName = subCommercialTypeName;
    }

    public Boolean getHasGift() {
        return hasGift;
    }

    public void setHasGift(Boolean hasGift) {
        this.hasGift = hasGift;
    }

    public Boolean getHasPromotion() {
        return hasPromotion;
    }

    public void setHasPromotion(Boolean hasPromotion) {
        this.hasPromotion = hasPromotion;
    }

    public Boolean getHasActivity() {
        return hasActivity;
    }

    public void setHasActivity(Boolean hasActivity) {
        this.hasActivity = hasActivity;
    }

    public Boolean getHasGroupon() {
        return hasGroupon;
    }

    public void setHasGroupon(Boolean hasGroupon) {
        this.hasGroupon = hasGroupon;
    }

    public Boolean getHasDiscount() {
        return hasDiscount;
    }

    public void setHasDiscount(Boolean hasDiscount) {
        this.hasDiscount = hasDiscount;
    }

    public Integer getShopType() {
        return shopType;
    }

    public void setShopType(Integer shopType) {
        this.shopType = shopType;
    }

    public Long getSyncBatch() {
        return syncBatch;
    }

    public void setSyncBatch(Long syncBatch) {
        this.syncBatch = syncBatch;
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

    public List<RecommendDish> getRecommendDishes() {
        return recommendDishes;
    }

    public void setRecommendDishes(List<RecommendDish> recommendDishes) {
        this.recommendDishes = recommendDishes;
    }

    public List<String> getMenuImages() {
        return menuImages;
    }

    public void setMenuImages(List<String> menuImages) {
        this.menuImages = menuImages;
    }
}