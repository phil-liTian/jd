package com.jd.mallcoo.mp.mp.contract.request.template;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 模板列表视图请求DTO
 * 对应 TemplateController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "模板列表视图请求")
public class TemplateListViewRequest {

    @Schema(description = "标题关键字")
    private String title;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "每页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
