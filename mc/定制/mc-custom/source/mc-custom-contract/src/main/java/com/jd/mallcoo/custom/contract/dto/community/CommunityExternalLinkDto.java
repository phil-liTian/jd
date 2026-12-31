package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class CommunityExternalLinkDto {
    /**
     * 主键ID
     */
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;

    /**
     * 缩略图
     */
    @JsonProperty("Thumbnail")
    @ApiModelProperty(name = "Thumbnail",value = "缩略图")
    private String thumbnail;

    /**
     * url
     */
    @JsonProperty(value = "Url")
    @ApiModelProperty(name = "Url",value = "Url")
    private String url;
    /**
     * 标题
     */
    @JsonProperty(value = "Title")
    @ApiModelProperty(name = "Title",value = "标题")
    private String title;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }
}
