package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.Pager;

import java.util.List;

public class PopListViewResponse {

    @JsonProperty("TuanList")
    private Pager<PopTuanListResponse> tuanList;

    @JsonProperty("CategoryList")
    private List<CategoryDto> categoryList;

    public Pager<PopTuanListResponse> getTuanList() {
        return tuanList;
    }

    public void setTuanList(Pager<PopTuanListResponse> tuanList) {
        this.tuanList = tuanList;
    }

    public List<CategoryDto> getCategoryList() {
        return categoryList;
    }

    public void setCategoryList(List<CategoryDto> categoryList) {
        this.categoryList = categoryList;
    }
}
