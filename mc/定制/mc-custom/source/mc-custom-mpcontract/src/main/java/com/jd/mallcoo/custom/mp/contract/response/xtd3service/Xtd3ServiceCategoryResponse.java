package com.jd.mallcoo.custom.mp.contract.response.xtd3service;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 新天地V3 MP 服务分类列表响应
 */
public class Xtd3ServiceCategoryResponse {

    private List<CategoryItem> list;

    public List<CategoryItem> getList() { return list; }
    public void setList(List<CategoryItem> list) { this.list = list; }

    public static class CategoryItem {
        private long id;
        private String categoryName;
        private String image;
        private Boolean isTop;
        private String topImage;
        private long sortOrder;
        private int bizStatus;
        private String createTime;
        private String updateTime;

        public long getId() { return id; }
        public void setId(long id) { this.id = id; }
        public String getCategoryName() { return categoryName; }
        public void setCategoryName(String categoryName) { this.categoryName = categoryName; }
        public String getImage() { return image; }
        public void setImage(String image) { this.image = image; }
        public Boolean getIsTop() { return isTop; }
        public void setIsTop(Boolean isTop) { this.isTop = isTop; }
        public String getTopImage() { return topImage; }
        public void setTopImage(String topImage) { this.topImage = topImage; }
        public long getSortOrder() { return sortOrder; }
        public void setSortOrder(long sortOrder) { this.sortOrder = sortOrder; }
        public int getBizStatus() { return bizStatus; }
        public void setBizStatus(int bizStatus) { this.bizStatus = bizStatus; }
        public String getCreateTime() { return createTime; }
        public void setCreateTime(String createTime) { this.createTime = createTime; }
        public String getUpdateTime() { return updateTime; }
        public void setUpdateTime(String updateTime) { this.updateTime = updateTime; }
    }
}
