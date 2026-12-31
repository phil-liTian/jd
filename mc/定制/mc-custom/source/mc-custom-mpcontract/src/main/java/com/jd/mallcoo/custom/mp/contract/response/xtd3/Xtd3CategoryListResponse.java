package com.jd.mallcoo.custom.mp.contract.response.xtd3;

import java.util.List;

public class Xtd3CategoryListResponse {

    private List<CategoryItem> list;

    public List<CategoryItem> getList() { return list; }
    public void setList(List<CategoryItem> list) { this.list = list; }

    public static class CategoryItem {
        private Long id;
        private String name;
        private String icon;
        private List<CardLevelImageItem> icons;
        private Integer sort;
        private Integer status;

        public Long getId() { return id; }
        public void setId(Long id) { this.id = id; }
        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
        public String getIcon() { return icon; }
        public void setIcon(String icon) { this.icon = icon; }
        public List<CardLevelImageItem> getIcons() { return icons; }
        public void setIcons(List<CardLevelImageItem> icons) { this.icons = icons; }
        public Integer getSort() { return sort; }
        public void setSort(Integer sort) { this.sort = sort; }
        public Integer getStatus() { return status; }
        public void setStatus(Integer status) { this.status = status; }
    }

    /** 卡级-图片（分类 icon 按卡级配置） */
    public static class CardLevelImageItem {
        private String cardLevelID;
        private String image;

        public String getCardLevelID() { return cardLevelID; }
        public void setCardLevelID(String cardLevelID) { this.cardLevelID = cardLevelID; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
    }
}
