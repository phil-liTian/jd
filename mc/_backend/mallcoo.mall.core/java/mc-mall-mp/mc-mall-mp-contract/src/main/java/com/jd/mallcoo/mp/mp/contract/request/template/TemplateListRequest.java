package com.jd.mallcoo.mp.mp.contract.request.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板列表请求DTO
 * 对应 TemplateController.List 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板列表请求")
public class TemplateListRequest {

    @Schema(description = "标题关键字")
    private String title;

    @Schema(description = "状态", example = "1")
    private Integer status;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
