package com.jd.mallcoo.mp.mp.contract.response.news;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 新功能列表页面响应DTO
 * 对应 .NET NewsController.NewFunctionList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "新功能列表页面响应")
public class NewFunctionListResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "分类ID")
    private Integer categoryID;
}
