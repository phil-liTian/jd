package com.jd.mallcoo.mp.host.mp.contract.request.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 小票列表视图V2请求
 * 分页POST接口，JSON请求体，小驼峰命名
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "小票列表视图V2请求")
public class TicketListViewV2Request {

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "场景名称")
    private String ticketName;

    @Schema(description = "投放名称")
    private String pointName;

    @Schema(description = "分页回调JS函数")
    private String jsFunc;

    @Schema(description = "页码")
    private Integer pageIndex = 1;

    @Schema(description = "每页记录数")
    private Integer pageSize = 10;
}
