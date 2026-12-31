package com.jd.mallcoo.mp.host.mp.contract.request.picks;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 优惠活动列表请求
 */
@Data
@Schema(description = "优惠活动列表请求")
public class ActivityListRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "类型", required = true)
    private Integer type;

    @Schema(description = "关键字")
    private String keyword;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;

    private String jsFunc;
}
