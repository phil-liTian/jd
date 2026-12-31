package com.jd.mallcoo.mp.mp.contract.response.selbusiness;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 选择商户首页响应DTO
 * 对应 .NET SelBusinessController.Index 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "选择商户首页响应")
public class IndexResponse {

    @Schema(description = "视图名称")
    private String viewName;
}
