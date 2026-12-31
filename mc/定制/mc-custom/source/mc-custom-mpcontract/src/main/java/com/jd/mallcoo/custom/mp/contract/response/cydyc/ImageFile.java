package com.jd.mallcoo.custom.mp.contract.response.cydyc;

import io.swagger.annotations.ApiModelProperty;

import java.io.Serializable;

public class ImageFile implements Serializable {
    /**
     * name
     */
    @ApiModelProperty(value = "图片名称")
    private String name;
    /**
     * url
     */
    @ApiModelProperty(value = "图片地址")
    private String url;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
