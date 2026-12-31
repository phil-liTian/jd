package com.jd.mallcoo.custom.contract.response.xtd3service;

import java.util.List;

/**
 * 新天地V3 C端 服务分类列表响应
 */
public class Xtd3ServiceCategoryListResponse {

    /** 分类ID */
    private long id;

    /** 分类名称 */
    private String categoryName;

    /** 首页展示图 */
    private String image;

    /** 是否置顶 */
    private Boolean isTop;

    /** 置顶大图 */
    private String topImage;

    /** 分类下的服务项列表 */
    private List<Xtd3ServiceItemDto> items;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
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

    public List<Xtd3ServiceItemDto> getItems() {
        return items;
    }

    public void setItems(List<Xtd3ServiceItemDto> items) {
        this.items = items;
    }
}
