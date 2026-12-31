package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 模板模型
 * 对应 C#: TemplateModel
 */
@Data
@Accessors(chain = true)
public class TemplateModel {

    //
    // 摘要:
    //     模板ID
    @JsonProperty("template_id")
    private String templateId;

    //
    // 摘要:
    //     模板标题
    private String title;

    //
    // 摘要:
    //     模板所属行业的一级行业
    @JsonProperty("primary_industry")
    private String primaryIndustry;

    //
    // 摘要:
    //     模板所属行业的二级行业
    @JsonProperty("deputy_industry")
    private String deputyIndustry;

    //
    // 摘要:
    //     模板内容
    private String content;

    //
    // 摘要:
    //     模板示例
    private String example;
}