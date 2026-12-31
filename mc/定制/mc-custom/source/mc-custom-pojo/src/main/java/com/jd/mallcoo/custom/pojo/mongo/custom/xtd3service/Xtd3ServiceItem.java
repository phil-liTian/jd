package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 服务项
 *
 * 复用旧表 XTDServiceConfig，通过 Level=2 标识服务项记录。
 * 字段映射与 XTDServiceConfig 保持一致（ServiceName、ParentId）。
 */
@Document(collection = "XTDServiceConfig")
public class Xtd3ServiceItem extends BaseMallIdEntity {

    /** 层级：2=服务项 */
    @Field(value = "Level")
    private int level = 2;

    /** 所属分类ID（旧表字段 ParentId） */
    @Field(value = "ParentId")
    private long categoryId;

    /** 服务名称（旧表字段 ServiceName） */
    @Field(value = "ServiceName")
    private String itemName;

    /** 列表小图 240×240 */
    @Field(value = "ThumbnailImage")
    private String thumbnailImage;

    /** 服务说明（限20字） */
    @Field(value = "Description")
    private String description;

    /** 富文本内容 */
    @Field(value = "Content")
    private String content;

    /** 排序权重，越小越靠前 */
    @Field(value = "SortOrder")
    private long sortOrder;

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public long getCategoryId() {
        return categoryId;
    }

    public void setCategoryId(long categoryId) {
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

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}
