package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3RightsPageResponse {

    private List<RightsItem> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<RightsItem> getList() { return list; }
    public void setList(List<RightsItem> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class RightsItem {
        private Long id;
        private String name;
        private Integer status;
        private Integer displayType;
        private String startTime;
        private String endTime;
        private Integer weight;
        private Integer type;
        private String redirectUrl;
        private Long categoryID;
        private String categoryName;
        /** 会员优惠名称（多个用逗号拼接，列表展示用） */
        private String memberPromotionNames;
        /** 卡级编码列表（多 tag 展示用） */
        private List<String> cardLevels;
        /** 是否精选 */
        private Boolean isFeatured;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
        public Integer getDisplayType() { return displayType; }
        public void setDisplayType(Integer displayType) { this.displayType = displayType; }
        public String getStartTime() { return startTime; }
        public void setStartTime(String startTime) { this.startTime = startTime; }
        public String getEndTime() { return endTime; }
        public void setEndTime(String endTime) { this.endTime = endTime; }
        public Integer getWeight() { return weight; }
        public void setWeight(Integer weight) { this.weight = weight; }
        public Integer getType() { return type; }
        public void setType(Integer type) { this.type = type; }
        public String getRedirectUrl() { return redirectUrl; }
        public void setRedirectUrl(String redirectUrl) { this.redirectUrl = redirectUrl; }
        public Long getCategoryID() { return categoryID; }
        public void setCategoryID(Long categoryID) { this.categoryID = categoryID; }
        public String getCategoryName() { return categoryName; }
        public void setCategoryName(String categoryName) { this.categoryName = categoryName; }
        public String getMemberPromotionNames() { return memberPromotionNames; }
        public void setMemberPromotionNames(String memberPromotionNames) { this.memberPromotionNames = memberPromotionNames; }
        public List<String> getCardLevels() { return cardLevels; }
        public void setCardLevels(List<String> cardLevels) { this.cardLevels = cardLevels; }
        public Boolean getIsFeatured() { return isFeatured; }
        public void setIsFeatured(Boolean isFeatured) { this.isFeatured = isFeatured; }
    }
}
