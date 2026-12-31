package com.jd.mallcoo.mp.host.mp.contract.request.maintenance;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 维保历史列表视图请求DTO
 * 对应 .NET MainTenanceController.HistoryListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "维保历史列表视图请求")
public class HistoryListViewRequest {

    @Schema(description = "审核状态")
    private String status;

    @Schema(description = "开始时间")
    private String beginTime;

    @Schema(description = "结束时间")
    private String endTime;

    @Schema(description = "商场ID")
    private Long mid;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "10")
    private Integer pageSize = 10;
}
