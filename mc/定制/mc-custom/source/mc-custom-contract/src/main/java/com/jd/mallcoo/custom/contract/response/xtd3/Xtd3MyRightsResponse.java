package com.jd.mallcoo.custom.contract.response.xtd3;

import java.util.List;

public class Xtd3MyRightsResponse {

    /** 当前卡级背景图 */
    private String selectedCardLevelBg;
    /** 分类列表（带 icon，按 sort） */
    private List<Category> categories;

    public static class Category {
        private Long id;
        private String name;
        private String icon;
        private Integer sort;
        /** 该分类下、按当前卡级过滤的权益（按 weight 降序） */
        private List<Rights> rights;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }
        public Integer getSort() { return sort; }
        public void setSort(Integer sort) { this.sort = sort; }
        public List<Rights> getRights() { return rights; }
        public void setRights(List<Rights> rights) { this.rights = rights; }
    }

    public static class Rights {
        private Long id;
        private String name;
        /** 类型：1海报 2月月领券 3积分换礼 */
        private Integer type;
        /** 该卡级下的权益图片（Type=1 海报） */
        private String image;
        /** 当前卡级下的优惠图片列表（Type=2 月月领券） */
        private List<Promotion> promotions;
        /** 当前卡级下的礼品图片列表（Type=3 积分换礼） */
        private List<Gift> gifts;
        /** 当前卡级下的背景图（Type=2/3，建议 716*832） */
        private String background;
        /** 广告图（Type=3 积分换礼，单张） */
        private String adImage;
        /** 广告图跳转地址（Type=3 积分换礼） */
        private String adImageRedirectUrl;
        /** 跳转地址（仅 Type=1 海报） */
        private String redirectUrl;
        private Integer weight;
        /** 展示期限类型：1长期 2时间段 */
        private Integer displayType;
        private String startTime;
        private String endTime;
        /** 是否符合当前卡级（true=当前卡级可享此权益） */
        private Boolean matchCardLevel;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
        public List<Promotion> getPromotions() { return promotions; }
        public void setPromotions(List<Promotion> promotions) { this.promotions = promotions; }
        public List<Gift> getGifts() { return gifts; }
        public void setGifts(List<Gift> gifts) { this.gifts = gifts; }
        public String getBackground() { return background; }
        public void setBackground(String background) { this.background = background; }
        public String getAdImage() { return adImage; }
        public void setAdImage(String adImage) { this.adImage = adImage; }
        public String getAdImageRedirectUrl() { return adImageRedirectUrl; }
        public void setAdImageRedirectUrl(String adImageRedirectUrl) { this.adImageRedirectUrl = adImageRedirectUrl; }
        public String getRedirectUrl() { return redirectUrl; }
        public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
        public Integer getWeight() { return weight; }
        public void setWeight(Integer weight) { this.weight = weight; }
        public Integer getDisplayType() { return displayType; }
        public void setDisplayType(Integer displayType) { this.displayType = displayType; }
        public String getStartTime() { return startTime; }
        public void setStartTime(String startTime) { this.startTime = startTime; }
        public String getEndTime() { return endTime; }
        public void setEndTime(String endTime) { this.endTime = endTime; }
        public Boolean getMatchCardLevel() { return matchCardLevel; }
        public void setMatchCardLevel(Boolean matchCardLevel) { this.matchCardLevel = matchCardLevel; }
    }

    /** Type=2 月月领券：当前卡级下的单个优惠及其图片 */
    public static class Promotion {
        private String promotionID;
        private String promotionName;
        /** 当前卡级下该优惠的图片 */
        private String image;

        public String getPromotionID() { return promotionID; }
        public void setPromotionID(String promotionID) { this.promotionID = promotionID; }
        public String getPromotionName() { return promotionName; }
        public void setPromotionName(String promotionName) { this.promotionName = promotionName; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    /** Type=3 积分换礼：当前卡级下的单个礼品及其图片 */
    public static class Gift {
        private String giftID;
        private String giftName;
        /** 当前卡级下该礼品的图片 */
        private String image;

        public String getGiftID() { return giftID; }
        public void setGiftID(String giftID) { this.giftID = giftID; }
        public String getGiftName() { return giftName; }
        public void setGiftName(String giftName) { this.giftName = giftName; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }

    public String getSelectedCardLevelBg() { return selectedCardLevelBg; }
    public void setSelectedCardLevelBg(String selectedCardLevelBg) { this.selectedCardLevelBg = selectedCardLevelBg; }
    public List<Category> getCategories() { return categories; }
    public void setCategories(List<Category> categories) { this.categories = categories; }
}
