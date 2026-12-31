package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class TuanAndCategoryListResponse {

    @JsonProperty("CategoryList")
    private List<CategoryDto> categoryList;

    @JsonProperty("TuanList")
    private List<TuanOfferDto> tuanList;

    public List<CategoryDto> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<CategoryDto> categoryList) {
        this.categoryList = categoryList;
    }

    public List<TuanOfferDto> getTuanList() {
        return tuanList;
    }

    public void setTuanList(List<TuanOfferDto> tuanList) {
        this.tuanList = tuanList;
    }
}
