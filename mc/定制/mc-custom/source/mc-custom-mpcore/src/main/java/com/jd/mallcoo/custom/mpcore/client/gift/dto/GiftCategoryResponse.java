package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GiftCategoryResponse extends ResponseModel<List<GiftCategoryModel>> {
    @JsonProperty("c")
    public long Count;
    /// <summary>
    /// 是否显示图片
    /// </summary>
    @JsonProperty("isp")
    public Boolean IsShowPic;
    @JsonProperty("cn")
    public String CoinName;
}
