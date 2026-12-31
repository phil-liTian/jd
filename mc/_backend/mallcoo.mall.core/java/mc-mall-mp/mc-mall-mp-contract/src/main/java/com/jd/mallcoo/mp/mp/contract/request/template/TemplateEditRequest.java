package com.jd.mallcoo.mp.mp.contract.request.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板编辑请求DTO
 * 对应 TemplateController.Edit 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板编辑请求")
public class TemplateEditRequest {

    @Schema(description = "模板ID", example = "1")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallID;
}
