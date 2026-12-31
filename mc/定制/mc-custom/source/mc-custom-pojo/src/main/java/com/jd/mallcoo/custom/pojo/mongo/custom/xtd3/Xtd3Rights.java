package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 新天地V3 权益主表
 */
@Document(collection = "Xtd3Rights")
public class Xtd3Rights extends BaseMallIdEntity {

    /** 权益名称 */
    @Field(value = "Name")
    private String name;

    /** 状态：1启用 0停用 */
    @Field(value = "Status")
    private Integer status = 1;

    /** 展示期限类型：1长期 2时间段 */
    @Field(value = "DisplayType")
    private Integer displayType;

    /** 起始时间（DisplayType=2 时有值） */
    @Field(value = "StartTime")
    private LocalDateTime startTime;

    /** 结束时间（DisplayType=2 时有值） */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /** 权重（C 端降序排序） */
    @Field(value = "Weight")
    private Integer weight;

    /** 类型：1海报 2月月领券 3积分换礼 */
    @Field(value = "Type")
    private Integer type;

    /** 跳转链接（仅 Type=1 海报） */
    @Field(value = "RedirectUrl")
    private String redirectUrl;

    /** 所属权益分类 ID */
    @Field(value = "CategoryID")
    private Long categoryID;

    /** 关联会员优惠（Type=2 月月领券，支持多个） */
    @Field(value = "MemberPromotions")
    private List<MemberPromotion> memberPromotions;

    /** 积分换礼列表（Type=3，支持多个；每个礼品含 ID/名称/按卡级图片） */
    @Field(value = "GiftItems")
    private List<GiftItem> giftItems;

    /** 按卡级背景图（Type=2/3，建议 716*832） */
    @Field(value = "Backgrounds")
    private List<CardLevelBackground> backgrounds;

    /** 广告图（Type=3 积分换礼，单张） */
    @Field(value = "AdImage")
    private String adImage;

    /** 广告图跳转地址（Type=3 积分换礼） */
    @Field(value = "AdImageRedirectUrl")
    private String adImageRedirectUrl;

    /** 是否精选（true=精选权益） */
    @Field(value = "IsFeatured")
    private Boolean isFeatured;

    /** 会员优惠条目（含卡级-图片列表） */
    public static class MemberPromotion {
        @Field(value = "PromotionID")
        private String promotionID;

        @Field(value = "PromotionName")
        private String promotionName;

        /** 卡级-图片列表（单张图=各卡级同图；多张图=各卡级分别配） */
        @Field(value = "Images")
        private List<CardLevelImage> images;

        public String getPromotionID() { return promotionID; }
        public void setPromotionID(String promotionID) { this.promotionID = promotionID; }
        public String getPromotionName() { return promotionName; }
        public void setPromotionName(String promotionName) { this.promotionName = promotionName; }
        public List<CardLevelImage> getImages() { return images; }
        public void setImages(List<CardLevelImage> images) { this.images = images; }
    }

    /** 积分换礼条目（含卡级-图片列表） */
    public static class GiftItem {
        @Field(value = "GiftID")
        private String giftID;

        @Field(value = "GiftName")
        private String giftName;

        /** 卡级-图片列表 */
        @Field(value = "Images")
        private List<CardLevelImage> images;

        public String getGiftID() { return giftID; }
        public void setGiftID(String giftID) { this.giftID = giftID; }
        public String getGiftName() { return giftName; }
        public void setGiftName(String giftName) { this.giftName = giftName; }
        public List<CardLevelImage> getImages() { return images; }
        public void setImages(List<CardLevelImage> images) { this.images = images; }
    }

    /** 卡级-图片（优惠/礼品图共用） */
    public static class CardLevelImage {
        @Field(value = "CardLevelID")
        private String cardLevelID;

        @Field(value = "Image")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    /** 卡级背景图（Type=2/3） */
    public static class CardLevelBackground {
        @Field(value = "CardLevelID")
        private String cardLevelID;

        @Field(value = "Image")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
    public Integer getDisplayType() { return displayType; }
    public void setDisplayType(Integer displayType) { this.displayType = displayType; }
    public LocalDateTime getStartTime() { return startTime; }
    public void setStartTime(LocalDateTime startTime) { this.startTime = startTime; }
    public LocalDateTime getEndTime() { return endTime; }
    public void setEndTime(LocalDateTime endTime) { this.endTime = endTime; }
    public Integer getWeight() { return weight; }
    public void setWeight(Integer weight) { this.weight = weight; }
    public Integer getType() { return type; }
    public void setType(Integer type) { this.type = type; }
    public String getRedirectUrl() { return redirectUrl; }
    public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
    public Long getCategoryID() { return categoryID; }
    public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
    public List<MemberPromotion> getMemberPromotions() { return memberPromotions; }
    public void setMemberPromotions(List<MemberPromotion> memberPromotions) { this.memberPromotions = memberPromotions; }
    public List<GiftItem> getGiftItems() { return giftItems; }
    public void setGiftItems(List<GiftItem> giftItems) { this.giftItems = giftItems; }
    public List<CardLevelBackground> getBackgrounds() { return backgrounds; }
    public void setBackgrounds(List<CardLevelBackground> backgrounds) { this.backgrounds = backgrounds; }
    public String getAdImage() { return adImage; }
    public void setAdImage(String adImage) { this.adImage = adImage; }
    public String getAdImageRedirectUrl() { return adImageRedirectUrl; }
    public void setAdImageRedirectUrl(String adImageRedirectUrl) { this.adImageRedirectUrl = adImageRedirectUrl; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
}
