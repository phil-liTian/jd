package com.jd.mallcoo.custom.mp.contract.response.jinguanghua;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;
import java.util.UUID;

public class CardCategoryModel implements Serializable {
    /**
     * 分类ID
     */
    @ApiModelProperty(value = "分类ID")
    private String categoryID;
    /**
     * 分类标题
     */
    @ApiModelProperty(value = "分类标题")
    private String title;

    public String getCategoryID() {
        return categoryID;
    }

    public void setCategoryID(String categoryID) {
        this.categoryID = categoryID;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
}
