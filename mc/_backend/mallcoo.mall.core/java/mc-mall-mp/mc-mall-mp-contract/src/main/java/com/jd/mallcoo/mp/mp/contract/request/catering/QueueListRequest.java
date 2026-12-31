package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 排号列表请求DTO
 * 对应 RestaurantController.QueueListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排号列表请求")
public class QueueListRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户ID", example = "10001")
    private Long shopID = 0L;

    @Schema(description = "用户ID", example = "user123")
    private Long userId;

    @Schema(description = "开始日期")
    private LocalDateTime startDate;

    @Schema(description = "结束日期")
    private LocalDateTime endDate;

    @Schema(description = "订单状态", example = "1")
    private Integer orderStatus;

    @Schema(description = "VIP状态", example = "1")
    private Integer vipStatus;

    @Schema(description = "手机号", example = "13800138000")
    private String mobile;

    @Schema(description = "JS回调函数", example = "refreshList")
    private String jsFunc = "";

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;
}
