package com.jd.mallcoo.cardvoucher.coupon.model;


import io.swagger.v3.oas.annotations.media.Schema;
import io.swagger.v3.oas.annotations.tags.Tag;

/**
 * 图文介绍
 */
@Tag(name = "图文介绍")
public class GraphicDesc {

    @Schema(description = "图片", required = false)
    private String ImgUrl;

    @Schema(description = "介绍", required = false)
    private String Desc;

    public String getImgUrl() {
        return ImgUrl;
    }

    public void setImgUrl(String imgUrl) {
        ImgUrl = imgUrl;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String desc) {
        Desc = desc;
    }
}
