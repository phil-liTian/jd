package com.jd.mallcoo.custom.mp.contract.request.xtd3service;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新天地V3 MP 服务项新建/编辑请求
 */
public class Xtd3ServiceItemRequest extends BaseMallIDRequest {

    /** 服务项ID（编辑时传，新建不传） */
    private Long id;

    /** 所属分类ID */
    private Long categoryId;

    /** 服务名称 */
    private String itemName;

    /** 列表小图 */
    private String thumbnailImage;

    /** 服务说明（限20字） */
    private String description;

    /** 富文本内容 */
    private String content;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public Long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(Long categoryId) {
        this.categoryId = categoryId;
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
