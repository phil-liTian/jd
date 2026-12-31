package com.jd.mallcoo.custom.mp.contract.request.xtd3;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

public class Xtd3SaveRightsRequest extends BaseMallIDRequest {

    @JsonProperty("ID")
    @ApiModelProperty(value = "权益ID，0表示新增")
    private Long id;

    @JsonProperty("Name")
    @ApiModelProperty(value = "权益名称")
    private String name;

    @JsonProperty("Status")
    @ApiModelProperty(value = "状态：1启用 0停用")
    private Integer status;

    @JsonProperty("DisplayType")
    @ApiModelProperty(value = "展示期限类型：1长期 2时间段")
    private Integer displayType;

    @JsonProperty("StartTime")
    @ApiModelProperty(value = "起始时间（DisplayType=2 时必填）")
    private LocalDateTime startTime;

    @JsonProperty("EndTime")
    @ApiModelProperty(value = "结束时间（DisplayType=2 时必填）")
    private LocalDateTime endTime;

    @JsonProperty("Weight")
    @ApiModelProperty(value = "权重（C 端降序排序）")
    private Integer weight;

    @JsonProperty("Type")
    @ApiModelProperty(value = "类型：1海报 2月月领券 3积分换礼")
    private Integer type;

    @JsonProperty("RedirectUrl")
    @ApiModelProperty(value = "跳转链接（仅 Type=1 海报）")
    private String redirectUrl;

    @JsonProperty("CategoryID")
    @ApiModelProperty(value = "所属权益分类ID")
    private Long categoryID;

    @JsonProperty("MemberPromotions")
    @ApiModelProperty(value = "会员优惠列表（Type=2 月月领券，支持多个）")
    private List<MemberPromotionItem> memberPromotions;

    @JsonProperty("GiftItems")
    @ApiModelProperty(value = "积分换礼列表（Type=3，支持多个，每个礼品含 ID/名称/卡级图片）")
    private List<GiftItem> giftItems;

    @JsonProperty("CardLevels")
    @ApiModelProperty(value = "卡级-图片关联列表（Type=1 海报，至少一条）")
    private List<CardLevelItem> cardLevels;

    @JsonProperty("Backgrounds")
    @ApiModelProperty(value = "按卡级背景图列表（Type=2/3，建议 716*832）")
    private List<CardLevelItem> backgrounds;

    @JsonProperty("AdImage")
    @ApiModelProperty(value = "广告图（Type=3 积分换礼，单张）")
    private String adImage;

    @JsonProperty("AdImageRedirectUrl")
    @ApiModelProperty(value = "广告图跳转地址（Type=3 积分换礼）")
    private String adImageRedirectUrl;

    @JsonProperty("IsFeatured")
    @ApiModelProperty(value = "是否精选：true精选 false非精选")
    private Boolean isFeatured;

    /** 会员优惠条目（Type=2） */
    public static class MemberPromotionItem {
        @JsonProperty("PromotionID")
        @ApiModelProperty(value = "优惠ID")
        private String promotionID;

        @JsonProperty("PromotionName")
        @ApiModelProperty(value = "优惠名称")
        private String promotionName;

        @JsonProperty("Images")
        @ApiModelProperty(value = "卡级-图片列表")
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
        @JsonProperty("GiftID")
        @ApiModelProperty(value = "礼品ID")
        private String giftID;

        @JsonProperty("GiftName")
        @ApiModelProperty(value = "礼品名称（冗余存储）")
        private String giftName;

        @JsonProperty("Images")
        @ApiModelProperty(value = "卡级-图片列表")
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
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("Image")
        @ApiModelProperty(value = "图片地址")
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    /** 卡级-图片（海报卡级图 / 背景图） */
    public static class CardLevelItem {
        @JsonProperty("CardLevelID")
        @ApiModelProperty(value = "卡级编码")
        private String cardLevelID;

        @JsonProperty("Image")
        @ApiModelProperty(value = "图片地址")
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
    public List<CardLevelItem> getCardLevels() { return cardLevels; }
    public void setCardLevels(List<CardLevelItem> cardLevels) { this.cardLevels = cardLevels; }
    public List<CardLevelItem> getBackgrounds() { return backgrounds; }
    public void setBackgrounds(List<CardLevelItem> backgrounds) { this.backgrounds = backgrounds; }
    public String getAdImage() { return adImage; }
    public void setAdImage(String adImage) { this.adImage = adImage; }
    public String getAdImageRedirectUrl() { return adImageRedirectUrl; }
    public void setAdImageRedirectUrl(String adImageRedirectUrl) { this.adImageRedirectUrl = adImageRedirectUrl; }
    public Boolean getIsFeatured() { return isFeatured; }
    public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
}
