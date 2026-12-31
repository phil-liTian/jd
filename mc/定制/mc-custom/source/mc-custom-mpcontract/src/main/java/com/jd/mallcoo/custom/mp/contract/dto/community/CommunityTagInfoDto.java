package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;

public class CommunityTagInfoDto {
    /**
     * 标签ID
     */
    @JsonProperty(value = "Id")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    private String name;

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

    public CommunityTagInfoDto() {
    }

    public CommunityTagInfoDto(long id, String name) {
        this.id = id;
        this.name = name;
    }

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
}
