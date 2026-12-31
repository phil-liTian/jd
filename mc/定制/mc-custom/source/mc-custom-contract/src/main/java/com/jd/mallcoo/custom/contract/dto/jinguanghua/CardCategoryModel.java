package com.jd.mallcoo.custom.contract.dto.jinguanghua;


import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;
import java.util.List;
import java.util.UUID;

public class CardCategoryModel implements Serializable {
    public CardCategoryModel() {
    }


    @ApiModelProperty(value = "分类ID")
    private String categoryID;


    @ApiModelProperty(value = "分类标题")
    private String title;


    @ApiModelProperty(value = "分类下储值卡列表")
    private List<JGHStoredValueCardModel> storedValueCardModels;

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

    public List<JGHStoredValueCardModel> getStoredValueCardModels() {
        return storedValueCardModels;
    }

    public void setStoredValueCardModels(List<JGHStoredValueCardModel> storedValueCardModels) {
        this.storedValueCardModels = storedValueCardModels;
    }
}
