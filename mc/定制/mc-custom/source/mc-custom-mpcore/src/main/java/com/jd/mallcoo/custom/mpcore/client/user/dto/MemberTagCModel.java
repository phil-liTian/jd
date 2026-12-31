package com.jd.mallcoo.custom.mpcore.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 标签内容
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class MemberTagCModel {
    /**
     * 标签ID
     */
    @JsonProperty("ID")
    private long id ;
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId ;
    /**
     * 标签名称
     */
    @JsonProperty("TagName")
    private String tagName ;
    /**
     * 详情
     */
    @JsonProperty("Content")
    private String content ;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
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
