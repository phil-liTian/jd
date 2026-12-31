package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class VideoMMSAttachmentsRequest {
    /**
     *类型
     *0：文本
     *1：视频
     * 2:语音
     * 3.图片
     */
    @JsonProperty("Type")
    @ApiModelProperty(value = "类型",name = "Type")
    private Integer type;
    /**
     * 内容
     * 本文素材直接传内容；文件素材时（图片、视频、音频等等）传url
     */
    @JsonProperty("Content")
    @ApiModelProperty(value = "内容:本文素材直接传内容；文件素材时（图片、视频、音频等等）传url",name = "Content")
    private String content;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
