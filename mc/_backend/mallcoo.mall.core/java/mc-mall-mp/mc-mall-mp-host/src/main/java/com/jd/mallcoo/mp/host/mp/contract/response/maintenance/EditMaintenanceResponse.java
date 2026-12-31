package com.jd.mallcoo.mp.host.mp.contract.response.maintenance;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑维保响应
 * 对应 .NET MainTenanceController.EditMaintenance 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑维保响应")
public class EditMaintenanceResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "维保ID")
    private Long maintenanceId;

    @Schema(description = "维保信息")
    private MaintenanceInfo maintenance;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    @Data
    @Schema(description = "维保信息")
    public static class MaintenanceInfo {
        @Schema(description = "维保ID")
        private Long id;
        @Schema(description = "商场ID")
        private Long mallId;
        @Schema(description = "维保状态")
        private Integer status;
    }
}
