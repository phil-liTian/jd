package com.jd.mallcoo.mp.mp.contract.request.bzlog;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业务日志对比全部列表查询请求
 * 对应 .NET BzLogController.LogListView 参数
 * <p>
 * 与 BzLogListRequest 的区别：mallId 可选、无 bzTypeId 条件。
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业务日志对比全部列表查询请求")
public class BzLogLogListRequest {

    @Schema(description = "商场ID（可选）", example = "10296")
    private Long mallId;

    @Schema(description = "操作开始时间", example = "2026-09-01 00:00:00")
    private String startTime;

    @Schema(description = "操作结束时间", example = "2026-09-19 23:59:59")
    private String endTime;

    @Schema(description = "关联业务实体ID", example = "1001")
    private String bzRefId;

    @Schema(description = "表名", example = "Shop")
    private String tableName;

    @Schema(description = "操作人（模糊查询）", example = "张三")
    private String operator;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
