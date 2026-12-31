package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;
import java.util.List;

/**
 * 排号日志响应DTO
 * 对应 RestaurantController.TicketLogView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排号日志响应")
public class TicketLogResponse {

    @Schema(description = "排号ID")
    private Long tid;

    @Schema(description = "日志列表")
    private List<TicketLogItemDto> logList;

    @Schema(description = "视图名称")
    private String viewName;
}
