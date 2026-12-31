package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.common.Pager;
import lombok.Data;

import java.util.List;

@Data
public class TuanListViewResponse {

    @JsonProperty("TuanList")
    private Pager<TuanOfferDto> tuanList;

    @JsonProperty("CategoryList")
    private List<CategoryDto> categoryList;
}
