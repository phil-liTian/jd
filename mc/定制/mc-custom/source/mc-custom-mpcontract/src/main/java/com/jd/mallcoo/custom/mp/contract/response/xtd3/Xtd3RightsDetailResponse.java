package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.time.LocalDateTime;
import java.util.List;

public class Xtd3RightsDetailResponse {

    private Long id;
    private String name;
    private Integer status;
    private Integer displayType;
    private LocalDateTime startTime;
    private LocalDateTime endTime;
    private Integer weight;
    private Integer type;
    private String redirectUrl;
    private Long categoryID;
    private List<MemberPromotionItem> memberPromotions;
    private List<GiftItem> giftItems;
    private List<CardLevelImage> cardLevels;
    private List<CardLevelImage> backgrounds;
    private String adImage;
    private String adImageRedirectUrl;
    private Boolean isFeatured;

    /** 会员优惠条目（Type=2） */
    public static class MemberPromotionItem {
        private String promotionID;
        private String promotionName;
        private List<CardLevelImageItem> images;

        public String getPromotionID() { return promotionID; }
        public void setPromotionID(String promotionID) { this.promotionID = promotionID; }
        public String getPromotionName() { return promotionName; }
        public void setPromotionName(String promotionName) { this.promotionName = promotionName; }
        public List<CardLevelImageItem> getImages() { return images; }
        public void setImages(List<CardLevelImageItem> images) { this.images = images; }
    }

    /** 积分换礼条目（Type=3） */
    public static class GiftItem {
        private String giftID;
        private String giftName;
        private List<CardLevelImageItem> images;

        public String getGiftID() { return giftID; }
        public void setGiftID(String giftID) { this.giftID = giftID; }
        public String getGiftName() { return giftName; }
        public void setGiftName(String giftName) { this.giftName = giftName; }
        public List<CardLevelImageItem> getImages() { return images; }
        public void setImages(List<CardLevelImageItem> images) { this.images = images; }
    }

    /** 卡级-图片（优惠/礼品图共用） */
    public static class CardLevelImageItem {
        private String cardLevelID;
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    /** 卡级-图片（海报卡级图 / 背景图） */
    public static class CardLevelImage {
        private String cardLevelID;
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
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
    public List<MemberPromotionItem> getMemberPromotions() { return memberPromotions; }
    public void setMemberPromotions(List<MemberPromotionItem> memberPromotions) { this.memberPromotions = memberPromotions; }
    public List<GiftItem> getGiftItems() { return giftItems; }
    public void setGiftItems(List<GiftItem> giftItems) { this.giftItems = giftItems; }
    public List<CardLevelImage> getCardLevels() { return cardLevels; }
    public void setCardLevels(List<CardLevelImage> cardLevels) { this.cardLevels = cardLevels; }
    public List<CardLevelImage> getBackgrounds() { return backgrounds; }
    public void setBackgrounds(List<CardLevelImage> backgrounds) { this.backgrounds = backgrounds; }
    public String getAdImage() { return adImage; }
    public void setAdImage(String adImage) { this.adImage = adImage; }
    public String getAdImageRedirectUrl() { return adImageRedirectUrl; }
    public void setAdImageRedirectUrl(String adImageRedirectUrl) { this.adImageRedirectUrl = adImageRedirectUrl; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
}
