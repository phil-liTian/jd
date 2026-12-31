package com.jd.mallcoo.mp.mp.contract.response.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板编辑页面响应DTO
 * 对应 TemplateController.Edit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板编辑页面响应")
public class TemplateEditResponse {

    @Schema(description = "模板信息")
    private TemplateDto template;

    @Schema(description = "状态选项(JSON字符串)")
    private String statusOptions;

    @Schema(description = "是否是新增")
    private Boolean isNew;
}
