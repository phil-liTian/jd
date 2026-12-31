package com.jd.mallcoo.sms.center.service.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-05
 */
public class CreateMMSTemplateResult  extends MMSV2BaseResult{
/**
 * 模板ID
 */
    @ApiModelProperty(value = "模板ID", name = "TemplateId")
    @JsonProperty("TemplateId")
    private String templateId ;

    public String getTemplateId() {
        return templateId;
    }

    public void setTemplateId(String templateId) {
        this.templateId = templateId;
    }
}
