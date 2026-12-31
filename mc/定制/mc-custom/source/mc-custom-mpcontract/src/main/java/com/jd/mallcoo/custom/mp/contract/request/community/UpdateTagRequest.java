package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class UpdateTagRequest extends BaseMallIDRequest {
    /**
     * 主键Id
     */
    @ApiModelProperty(value = "主键Id",name = "Id")
    @JsonProperty("Id")
    private long id;
    /**
     * 标签名称
     */
    @ApiModelProperty(value = "标签名称",name = "Name")
    @JsonProperty("Name")
    private  String name;
    /**
     * 缩略图
     */
    @ApiModelProperty(value = "缩略图",name = "Thumbnail")
    @JsonProperty("Thumbnail")
    private String thumbnail;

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

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }
}
