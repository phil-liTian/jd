package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class TagBannerDto extends ImageTextInfoDto {
    /**
     * 标签ID
     */
    @JsonProperty(value = "TagId")
    private long tagId;
    /**
     * 标签名称
     */
    @JsonProperty(value = "TagName")
    private String tagName;

    /**
     * 标签ID
     */
    @JsonProperty("TagNo")
    private String tagNo;

    public String getTagNo() {
        return tagNo;
    }

    public void setTagNo(String tagNo) {
        this.tagNo = tagNo;
    }

    public long getTagId() {
        return tagId;
    }

    public void setTagId(long tagId) {
        this.tagId = tagId;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }
}
