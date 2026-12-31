package com.jd.mallcoo.custom.mp.contract.response.xtd3service;

import java.util.List;

/**
 * 新天地V3 MP 服务项分页响应
 */
public class Xtd3ServiceItemPageResponse {

    private List<ItemDto> list;
    private Integer total;
    private Integer pageIndex;
    private Integer pageSize;

    public List<ItemDto> getList() { return list; }
    public void setList(List<ItemDto> list) { this.list = list; }
    public Integer getTotal() { return total; }
    public void setTotal(Integer total) { this.total = total; }
    public Integer getPageIndex() { return pageIndex; }
    public void setPageIndex(Integer pageIndex) { this.pageIndex = pageIndex; }
    public Integer getPageSize() { return pageSize; }
    public void setPageSize(Integer pageSize) { this.pageSize = pageSize; }

    public static class ItemDto {
        private long id;
        private long categoryId;
        private String categoryName;
        private String itemName;
        private String thumbnailImage;
        private String description;
        private long sortOrder;
        private int bizStatus;
        private String createTime;
        private String updateTime;

        public long getId() { return id; }
        public void setId(long id) { this.id = id; }
        public long getCategoryId() { return categoryId; }
        public void setCategoryId(long categoryId) { this.categoryId = categoryId; }
        public String getCategoryName() { return categoryName; }
        public void setCategoryName(String categoryName) { this.categoryName = categoryName; }
        public String getItemName() { return itemName; }
        public void setItemName(String itemName) { this.itemName = itemName; }
        public String getThumbnailImage() { return thumbnailImage; }
        public void setThumbnailImage(String thumbnailImage) { this.thumbnailImage = thumbnailImage; }
        public String getDescription() { return description; }
        public void setDescription(String description) { this.description = description; }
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
