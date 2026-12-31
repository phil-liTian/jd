package com.jd.mallcoo.mp.mp.contract.request.bzlog;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 业务日志列表查询请求
 * 对应 .NET BzLogController.ListView / LogListView 参数
 * <p>
 * 前端以 application/json 提交，参数包裹在单个对象中。
 *
 * @author mallcoo
 */
@Data
@Schema(description = "业务日志列表查询请求")
public class BzLogListRequest {

    @Schema(description = "商场ID", example = "10296")
    private Long mallId;

    @Schema(description = "操作开始时间", example = "2026-09-01 00:00:00")
    private String startTime;

    @Schema(description = "操作结束时间", example = "2026-09-19 23:59:59")
    private String endTime;

    @Schema(description = "业务类型ID", example = "1")
    private Integer bzTypeId;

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
