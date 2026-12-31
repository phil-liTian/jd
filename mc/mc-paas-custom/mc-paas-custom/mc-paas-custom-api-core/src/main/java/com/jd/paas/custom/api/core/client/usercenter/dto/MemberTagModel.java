package com.jd.paas.custom.api.core.client.usercenter.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @Author penghaiqing3
 * @Date 2025/11/24 10:53
 * @Desc TODO
 */
public class MemberTagModel {
    @JsonProperty("ID")
    private Long Id;
    @JsonProperty("MallID")
    private Long mallId;
    @JsonProperty("TagName")
    private String tagName;
    @JsonProperty("Content")
    private String content;

    public Long getId() {
        return Id;
    }

    public void setId(Long id) {
        Id = id;
    }

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }
}
