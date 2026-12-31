package com.jd.mallcoo.mp.mp.contract.response.template;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板信息")
public class TemplateDto {

    @JsonProperty("ID")
    @Schema(description = "模板主键ID")
    private Long id;

    @JsonProperty("TemplateID")
    @Schema(description = "模板ID")
    private String templateID;

    @JsonProperty("Title")
    @Schema(description = "模板标题")
    private String title;

    @JsonProperty("TempContent")
    @Schema(description = "原始模板内容")
    private String tempContent;

    @JsonProperty("Content")
    @Schema(description = "模板内容")
    private String content;

    @JsonProperty("Status")
    @Schema(description = "状态", example = "1")
    private Integer status;

    @JsonProperty("StatusName")
    @Schema(description = "状态名称")
    private String statusName;
}
