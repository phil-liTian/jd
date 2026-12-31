package com.jd.mallcoo.custom.core.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

public class GiftCategoryResponse extends ResponseModel<List<GiftCategoryResponse.GiftCategoryModel>> {
    @JsonProperty("c")
    public long Count;
    /// <summary>
    /// 是否显示图片
    /// </summary>
    @JsonProperty("isp")
    public Boolean IsShowPic;
    @JsonProperty("cn")
    public String CoinName;
    public static class GiftCategoryModel {
        /// <summary>
        /// 自增ID
        /// </summary>
        public Long ID;

        /// <summary>
        /// 分类名称
        /// </summary>
        @JsonProperty("n")
        public String Name;

        /// <summary>
        /// 分类图片
        /// </summary>
        @JsonProperty("p")
        public String Photo;

        /// <summary>
        /// 分类排序
        /// </summary>
        @JsonProperty("s")
        public Integer Sort;
    }
}