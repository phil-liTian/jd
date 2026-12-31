package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import java.util.List;

@Data
public class ActivityGoodsListViewResponse {

    @JsonProperty("TuanList")
    private List<TuanOfferDto> tuanList;
    @JsonProperty("CategoryList")
    private List<CategoryDto> categoryList;
}
