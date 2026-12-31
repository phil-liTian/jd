package com.jd.mallcoo.cardvoucher.contract.dto.mp.config;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 导出任务列表查询请求（平铺筛选条件）
 */
@Data
@Schema(description = "导出任务列表查询请求")
public class ExportTaskRequest {

    @Schema(description = "导出类型；null 表示不过滤")
    private Integer exportTaskType;

    @Schema(description = "导出状态；null 表示不过滤")
    private Integer status;

    @Schema(description = "导出时间起（ExportInTime）")
    private LocalDateTime exportTimeBegin;

    @Schema(description = "导出时间止（ExportInTime）")
    private LocalDateTime exportTimeEnd;

    @Schema(description = "页码")
    private int pageIndex;

    @Schema(description = "页大小")
    private int pageSize;
}
