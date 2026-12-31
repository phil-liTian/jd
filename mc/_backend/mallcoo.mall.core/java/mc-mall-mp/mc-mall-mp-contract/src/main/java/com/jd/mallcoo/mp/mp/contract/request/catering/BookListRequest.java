package com.jd.mallcoo.mp.mp.contract.request.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.Date;

/**
 * 订座列表请求DTO
 * 对应 RestaurantController.BookListView
 *
 * @author mallcoo
 */
@Data
@Schema(description = "订座列表请求")
public class BookListRequest {

    @Schema(description = "商场ID", example = "1001")
    private Long mallID;

    @Schema(description = "商户ID", example = "10001")
    private Long shopID = 0L;

    @Schema(description = "用户ID", example = "user123")
    private String userId;

    @Schema(description = "开始日期")
    private LocalDateTime startDate;

    @Schema(description = "结束日期")
    private LocalDateTime endDate;

    @Schema(description = "状态", example = "1")
    private Integer status;

    @Schema(description = "JS回调函数", example = "refreshList")
    private String jsFunc = "";

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;
}
