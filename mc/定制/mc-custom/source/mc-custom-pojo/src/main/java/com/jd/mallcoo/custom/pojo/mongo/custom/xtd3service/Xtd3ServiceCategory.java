package com.jd.mallcoo.custom.pojo.mongo.custom.xtd3service;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 新天地V3 服务分类
 *
 * 复用旧表 XTDServiceConfig，通过 Level=1 标识分类记录。
 * 字段映射与 XTDServiceConfig 保持一致，不再使用 Modules 关联。
 */
@Document(collection = "XTDServiceConfig")
public class Xtd3ServiceCategory extends BaseMallIdEntity {

    /** 层级：1=分类 */
    @Field(value = "Level")
    private int level = 1;

    /** 分类名称（旧表字段 ServiceName） */
    @Field(value = "ServiceName")
    private String categoryName;

    /** 首页展示图 308×308 */
    @Field(value = "Image")
    private String image;

    /** 是否置顶（同商场最多一个） */
    @Field(value = "IsTop")
    private Boolean isTop;

    /** 置顶大图 652×200 */
    @Field(value = "TopImage")
    private String topImage;

    /** 排序权重，越小越靠前 */
    @Field(value = "SortOrder")
    private long sortOrder;

    public int getLevel() {
        return level;
    }

    public void setLevel(int level) {
        this.level = level;
    }

    public String getCategoryName() {
        return categoryName;
    }

    public void setCategoryName(String categoryName) {
        this.categoryName = categoryName;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }

    public Boolean getIsTop() {
        return isTop;
    }

    public void setIsTop(Boolean isTop) {
        this.isTop = isTop;
    }

    public String getTopImage() {
        return topImage;
    }

    public void setTopImage(String topImage) {
        this.topImage = topImage;
    }

    public long getSortOrder() {
        return sortOrder;
    }

    public void setSortOrder(long sortOrder) {
        this.sortOrder = sortOrder;
    }
}
