package com.jd.mallcoo.mp.host.mp.contract.request.custompage;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 自定义页面项列表视图请求
 */
@Data
@Schema(description = "自定义页面项列表视图请求")
public class CustomPageItemListViewRequest {

    @Schema(description = "ID")
    private Long id;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "名称")
    private String name;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "排序字段")
    private String sf;

    @Schema(description = "排序方向")
    private String sd;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
