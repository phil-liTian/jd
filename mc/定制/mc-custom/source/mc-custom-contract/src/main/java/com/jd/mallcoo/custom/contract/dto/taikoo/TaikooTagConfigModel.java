package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class TaikooTagConfigModel {

    @ApiModelProperty(value = "MP标签ID")
    @JsonProperty("TagID")
    private Long tagID;

    @ApiModelProperty(value = "中台标签名")
    @JsonProperty("TagName")
    private String  tagName;

    @ApiModelProperty(value = "合作方")
    @JsonProperty("Partner")
    private String partner;

    public Long getTagID() {
        return tagID;
    }

    public void setTagID(Long tagID) {
        this.tagID = tagID;
    }

    public String getTagName() {
        return tagName;
    }

    public void setTagName(String tagName) {
        this.tagName = tagName;
    }

    public String getPartner() {
        return partner;
    }

    public void setPartner(String partner) {
        this.partner = partner;
    }
}
