package com.jd.mallcoo.mp.host.mp.contract.response.maintenance;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 根据ID获取维保响应
 * 对应 .NET MainTenanceController.GetByID 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "根据ID获取维保响应")
public class GetByIDResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "维保ID")
    private Long maintenanceId;

    @Schema(description = "维保信息")
    private MaintenanceInfo maintenanceInfo;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;

    /**
     * 维保信息DTO
     */
    @Data
    @Schema(description = "维保信息")
    public static class MaintenanceInfo {

        @Schema(description = "维保ID")
        private Long id;

        @Schema(description = "商场ID")
        private Long mallId;

        @Schema(description = "维保状态")
        private Integer status;

        @Schema(description = "维保开始时间")
        private String beginTime;

        @Schema(description = "维保结束时间")
        private String endTime;
    }
}
