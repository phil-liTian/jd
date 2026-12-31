package com.jd.mallcoo.mp.host.mp.contract.response.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存模板响应
 * 对应 .NET TemplateController.TemplateDoEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存模板响应")
public class TemplateDoEditResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "模板ID")
    private Long templateId;

    @Schema(description = "模板数据")
    private com.jd.mallcoo.mp.mp.contract.response.template.TemplateDto templateDict;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
