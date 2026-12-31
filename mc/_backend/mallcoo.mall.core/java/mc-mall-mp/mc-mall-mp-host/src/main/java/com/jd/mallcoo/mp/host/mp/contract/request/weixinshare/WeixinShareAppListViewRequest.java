package com.jd.mallcoo.mp.host.mp.contract.request.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享应用列表视图请求
 */
@Data
@Schema(description = "微信分享应用列表视图请求")
public class WeixinShareAppListViewRequest {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "应用商场ID")
    private Long appMallID;

    @Schema(description = "排序字段")
    private String sf;

    @Schema(description = "排序方向")
    private String sd;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
