package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * Row模板DTO
 */
@Data
@Schema(description = "Row模板")
public class RowTemplateDto {
    
    @Schema(description = "模板ID")
    private Long id;
    
    @Schema(description = "模板编号")
    private String templateID;
    
    @Schema(description = "模板名称")
    private String name;
    
    @Schema(description = "模板缩略图")
    private String photo;
    
    @Schema(description = "模板样式类")
    private String tmplClass;
    
    @Schema(description = "排序")
    private Integer rank;
    
    @Schema(description = "状态")
    private Integer status;
    
    @Schema(description = "描述")
    private String desc;
}
