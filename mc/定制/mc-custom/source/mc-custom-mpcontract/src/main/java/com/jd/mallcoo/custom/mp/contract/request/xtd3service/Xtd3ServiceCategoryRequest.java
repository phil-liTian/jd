package com.jd.mallcoo.custom.mp.contract.request.xtd3service;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新天地V3 MP 服务分类新建/编辑请求
 */
public class Xtd3ServiceCategoryRequest extends BaseMallIDRequest {

    /** 分类ID（编辑时传，新建不传） */
    private Long id;

    /** 分类名称 */
    private String categoryName;

    /** 首页展示图 308×308 */
    private String image;

    /** 是否置顶 */
    private Boolean isTop;

    /** 置顶大图 652×200 */
    private String topImage;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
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
}
