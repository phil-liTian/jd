package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 排队列表视图响应
 * 对应 .NET: QueueListViewResponse
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排队列表视图响应")
public class QueueListViewResponse {

    @Schema(description = "排队列表")
    private List<TicketItemModel> list;

    @Schema(description = "分页导航HTML")
    private String pager;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;

    @Schema(description = "总记录数")
    private Long totalCount;

    @Schema(description = "视图名称")
    private String viewName;
}
