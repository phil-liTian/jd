package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 商场兴趣标签
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class CommunityTagDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty("Name")
    @ApiModelProperty(name = "Name",value = "标签名称")
    private  String name;
    /**
     * 缩略图
     */
    @JsonProperty("Thumbnail")
    @ApiModelProperty(name = "Thumbnail",value = "缩略图")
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
