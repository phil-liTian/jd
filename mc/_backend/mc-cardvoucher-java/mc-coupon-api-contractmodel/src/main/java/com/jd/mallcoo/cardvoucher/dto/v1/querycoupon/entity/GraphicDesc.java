package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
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
    @Schema(description = "图片")
    private String imgUrl;

    /**
     * 介绍
     */
    @JsonProperty("Desc")
    @Schema(description = "介绍")
    private String desc;
}
