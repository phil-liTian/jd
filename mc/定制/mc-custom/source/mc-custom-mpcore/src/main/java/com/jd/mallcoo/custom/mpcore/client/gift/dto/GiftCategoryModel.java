package com.jd.mallcoo.custom.mpcore.client.gift.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

public class GiftCategoryModel {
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
