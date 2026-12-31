package com.jd.mallcoo.custom.contract.response.xtd3service;

/**
 * 新天地V3 C端 服务项详情响应
 */
public class Xtd3ServiceItemDetailResponse {

    /** 服务项ID */
    private long id;

    /** 所属分类ID */
    private long categoryId;

    /** 分类名称 */
    private String categoryName;

    /** 服务名称 */
    private String itemName;

    /** 列表小图 */
    private String thumbnailImage;

    /** 服务说明 */
    private String description;

    /** 富文本内容 */
    private String content;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
        this.categoryId = categoryId;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getItemName() {
        return itemName;
    }

    public void setItemName(String itemName) {
        this.itemName = itemName;
    }

    public String getThumbnailImage() {
        return thumbnailImage;
    }

    public void setThumbnailImage(String thumbnailImage) {
        this.thumbnailImage = thumbnailImage;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
