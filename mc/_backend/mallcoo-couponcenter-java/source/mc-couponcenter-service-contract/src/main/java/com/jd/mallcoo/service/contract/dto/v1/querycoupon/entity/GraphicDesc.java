package com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 图文介绍
 */
@ApiModel("图文介绍")
public class GraphicDesc {

    @ApiModelProperty(value = "图片", required = false)
    private String ImgUrl;

    @ApiModelProperty(value = "介绍", required = false)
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
