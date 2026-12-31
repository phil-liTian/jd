package com.jd.mallcoo.mp.mp.contract.request.template;

import com.jd.mallcoo.mp.pojo.entity.other.Template;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存模板请求
 * 对应 .NET TemplateController.TemplateDoEdit 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存模板请求")
public class TemplateDoEditRequest {

    @Schema(description = "模板数据")
    private Template model;

    @Schema(description = "相似模板ID")
    private String similarTemplateID;
}
