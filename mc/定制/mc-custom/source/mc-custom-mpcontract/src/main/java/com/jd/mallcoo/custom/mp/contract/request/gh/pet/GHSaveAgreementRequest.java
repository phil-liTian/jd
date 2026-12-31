package com.jd.mallcoo.custom.mp.contract.request.gh.pet;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

public class GHSaveAgreementRequest extends BaseMallIDRequest {

    @JsonProperty("Title")
    @ApiModelProperty(value = "协议标题")
    private String title;

    @JsonProperty("Content")
    @ApiModelProperty(value = "协议正文（富文本HTML）")
    private String content;

    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getContent() { return content; }
    public void setContent(String content) { this.content = content; }
}
