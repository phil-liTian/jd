package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 模板DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板")
public class TemplateDto {

    @JsonProperty("TemplateId")
    @Schema(description = "模板ID")
    private String templateId;

    @JsonProperty("Name")
    @Schema(description = "模板名称")
    private String name;

    @JsonProperty("Content")
    @Schema(description = "模板内容")
    private String content;

    @JsonProperty("Items")
    @Schema(description = "功能列表")
    private List<TemplateItemDto> items;
}
