package com.jd.mallcoo.custom.mp.contract.response.xtd3service;

/**
 * 新天地V3 MP 服务项详情响应
 */
public class Xtd3ServiceItemDetailResponse {

    /** 服务项ID */
    private long id;

    /** 所属分类ID */
    private long categoryId;

    /** 服务名称 */
    private String itemName;

    /** 列表小图 */
    private String thumbnailImage;

    /** 服务说明 */
    private String description;

    /** 富文本内容 */
    private String content;

    public long getId() { return id; }
    public void setId(long id) { this.id = id; }
    public long getCategoryId() { return categoryId; }
    public void setCategoryId(long categoryId) { this.categoryId = categoryId; }
    public String getItemName() { return itemName; }
    public void setItemName(String itemName) { this.itemName = itemName; }
    public String getThumbnailImage() { return thumbnailImage; }
    public void setThumbnailImage(String thumbnailImage) { this.thumbnailImage = thumbnailImage; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getContent() { return content; }
    public void setContent(String content) { this.content = content; }
}
