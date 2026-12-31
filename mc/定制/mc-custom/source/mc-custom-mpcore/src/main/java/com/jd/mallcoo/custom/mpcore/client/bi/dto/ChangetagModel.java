package com.jd.mallcoo.custom.mpcore.client.bi.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.io.Serializable;

public class ChangetagModel implements Serializable {
    @JsonProperty("MallId")
    private Long mallId;
    @JsonProperty("UserId")
    private Long userId;
    @JsonProperty("TagGroup")
    private String tagGroup;
    @JsonProperty("TagName")
    private String tagName;
    @JsonProperty("TagValue")
    private String tagValue;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    public Long getUserId() {
        return userId;
    }

    public void setUserId(Long userId) {
        this.userId = userId;
    }

    public String getTagGroup() {
        return tagGroup;
    }

    public void setTagGroup(String tagGroup) {
        this.tagGroup = tagGroup;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public String getTagValue() {
        return tagValue;
    }

    public void setTagValue(String tagValue) {
        this.tagValue = tagValue;
    }
}