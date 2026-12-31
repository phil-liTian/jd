package com.jd.mallcoo.custom.contract.response.xtd3service;

/**
 * 新天地V3 C端 服务项简要信息（分类列表中展示）
 */
public class Xtd3ServiceItemDto {

    /** 服务项ID */
    private long id;

    /** 服务名称 */
    private String itemName;

    /** 列表小图 */
    private String thumbnailImage;

    /** 服务说明 */
    private String description;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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
}
