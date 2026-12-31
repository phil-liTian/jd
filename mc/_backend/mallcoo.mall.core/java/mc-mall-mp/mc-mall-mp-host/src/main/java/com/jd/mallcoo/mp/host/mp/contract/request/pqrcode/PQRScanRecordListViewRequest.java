package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 扫码记录列表视图请求
 */
@Data
@Schema(description = "扫码记录列表视图请求")
public class PQRScanRecordListViewRequest {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "开始时间", example = "2026-05-18 00:00:00")
    private String startTime;

    @Schema(description = "结束时间", example = "2026-05-20 00:00:00")
    private String endTime;

    @Schema(description = "场景名称")
    private String scene;

    @Schema(description = "投放点名称")
    private String location;

    @Schema(description = "业务类型")
    private Integer businessType;

    @Schema(description = "统计类型")
    private Integer statisticType;

    @Schema(description = "分页回调函数")
    private String jsFunc;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;
}