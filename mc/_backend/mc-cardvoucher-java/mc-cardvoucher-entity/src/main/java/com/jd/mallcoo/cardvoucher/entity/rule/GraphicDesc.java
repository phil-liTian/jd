package com.jd.mallcoo.cardvoucher.entity.rule;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 图文介绍
 */
@Data
public class GraphicDesc {

    /**
     * 图片
     */
    @JsonProperty("ImgUrl")
    private String imgUrl;

    /**
     * 介绍
     */
    @JsonProperty("Desc")
    private String desc;
}