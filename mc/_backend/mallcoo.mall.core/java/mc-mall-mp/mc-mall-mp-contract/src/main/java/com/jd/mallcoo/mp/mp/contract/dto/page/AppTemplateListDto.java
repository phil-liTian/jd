package com.jd.mallcoo.mp.mp.contract.dto.page;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 应用模板列表DTO
 */
@Data
@Schema(description = "应用模板列表")
public class AppTemplateListDto {
    
    @Schema(description = "模板列表")
    private List<AppTemplateItemDto> templates;
}
