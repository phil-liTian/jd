package com.jd.mallcoo.mp.host.mp.contract.response.maintenance;

import com.jd.mallcoo.mp.pojo.entity.maintenance.MaintenanceHistory;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 维保历史列表页面响应DTO
 * 对应 .NET MainTenanceController.HistoryList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "维保历史列表页面响应")
public class HistoryListPageResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "维保历史列表")
    private List<MaintenanceHistory> historyList;

    @Schema(description = "总数")
    private Long total;

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页大小")
    private Integer pageSize;
}
