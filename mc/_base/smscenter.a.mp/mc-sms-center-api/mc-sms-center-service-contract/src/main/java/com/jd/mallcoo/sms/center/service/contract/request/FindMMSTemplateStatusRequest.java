package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class FindMMSTemplateStatusRequest {
    /**
     * 项目MallID
     */
    @ApiModelProperty(value = "项目MallID",name = "MallID")
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 模板ID
     */
    @ApiModelProperty(value = "模板ID",name = "TemplateId")
    @JsonProperty("TemplateId")
    private String templateId;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getTemplateId() {
        return templateId;
    }

    public void setTemplateId(String templateId) {
        this.templateId = templateId;
    }
}
