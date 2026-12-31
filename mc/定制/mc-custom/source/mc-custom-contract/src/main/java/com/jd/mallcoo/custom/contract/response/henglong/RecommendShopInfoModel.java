package com.jd.mallcoo.custom.contract.response.henglong;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class RecommendShopInfoModel {

    @ApiModelProperty(value = "ID",name = "ID")
    @JsonProperty("ID")
    private long id;

    /**
     * 名称 / 说明
     */
    @ApiModelProperty(value = "名称 / 说明")
    private String name;

    /**
     * 图片
     */
    @ApiModelProperty(value = "图片")
    private String image;


    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getImage() {
        return image;
    }

    public void setImage(String image) {
        this.image = image;
    }



}
