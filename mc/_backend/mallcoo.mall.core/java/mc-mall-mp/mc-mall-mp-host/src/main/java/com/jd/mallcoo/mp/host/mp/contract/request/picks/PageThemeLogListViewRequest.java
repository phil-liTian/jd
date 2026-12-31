package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 页面配色历史列表视图请求
 */
@Data
@Schema(description = "页面配色历史列表视图请求")
public class PageThemeLogListViewRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "排序字段")
    private String sf;

    @Schema(description = "排序方向")
    private String sd;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;

    private String jsFunc;
}
