package com.jd.mallcoo.mp.host.mp.contract.response.maintenance;

import com.jd.mallcoo.mp.mp.contract.dto.MaintenanceViewModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 维保列表视图响应DTO
 * 对应 .NET MainTenanceController.ListView 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "维保列表视图响应")
public class ListViewResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "维保列表")
    private List<MaintenanceViewModel> list;

    @Schema(description = "总数")
    private Long total;

    @Schema(description = "当前页码")
    private Integer pageIndex;

    @Schema(description = "每页大小")
    private Integer pageSize;
}
