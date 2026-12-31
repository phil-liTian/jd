package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-09-19
 */
public class CommunityTagInfoDto {
    /**
     * 标签ID
     */
    @JsonProperty(value = "Id")
    @ApiModelProperty(name = "Id",value = "标签ID")
    private long id;
    /**
     * 标签名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name",value = "标签名称")
    private String name;
    /**
     * 标签No
     */
    @JsonProperty("TagNo")
    @ApiModelProperty(name = "TagNo",value = "标签No")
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
