package com.jd.mallcoo.custom.contract.response.jinguanghua;

import com.jd.mallcoo.custom.contract.dto.jinguanghua.CardCategoryModel;
import com.jd.mallcoo.custom.contract.dto.jinguanghua.TopImageModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class GetStoredCardListResponse {

    /**
     * 头图列表
     */
    @ApiModelProperty(value = "头图列表")
    private List<TopImageModel> imageList;

    /**
     * 储值卡分类列表
     */
    @ApiModelProperty(value = "储值卡分类列表")
    private List<CardCategoryModel> categoryList;

    public List<TopImageModel> getImageList() {
        return imageList;
    }

    public void setImageList(List<TopImageModel> imageList) {
        this.imageList = imageList;
    }

    public List<CardCategoryModel> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<CardCategoryModel> categoryList) {
        this.categoryList = categoryList;
    }
}
