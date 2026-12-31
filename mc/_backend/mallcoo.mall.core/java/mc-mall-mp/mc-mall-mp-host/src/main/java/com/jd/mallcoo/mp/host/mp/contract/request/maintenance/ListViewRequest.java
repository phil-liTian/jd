package com.jd.mallcoo.mp.host.mp.contract.request.maintenance;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 维保列表视图请求DTO
 * 对应 .NET MainTenanceController.ListView 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "维保列表视图请求")
public class ListViewRequest {

    @Schema(description = "区域代码")
    private String areaCode;

    @Schema(description = "是否紧急延期")
    private Boolean isEmergencyDelay;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "停用开始时间")
    private String stopStartTime;

    @Schema(description = "停用结束时间")
    private String stopEndTime;

    @Schema(description = "商场类型")
    private Integer mallType;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "回调函数")
    private String strFunc;

    @Schema(description = "页码", defaultValue = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", defaultValue = "20")
    private Integer pageSize = 20;
}
