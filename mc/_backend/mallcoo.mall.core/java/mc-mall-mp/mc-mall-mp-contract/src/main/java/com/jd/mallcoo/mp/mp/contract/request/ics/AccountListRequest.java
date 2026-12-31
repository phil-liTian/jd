package com.jd.mallcoo.mp.mp.contract.request.ics;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 智能客服账号列表请求DTO
 * 对应 .NET IcsController.AccountListView 参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "智能客服账号列表请求")
public class AccountListRequest {

    @Schema(description = "状态", example = "1")
    private Integer status;

    @Schema(description = "商场ID", example = "1001")
    private Long mallId;

    @Schema(description = "机器人类型", example = "1")
    private Integer robotType;

    @Schema(description = "JS回调函数", example = "refreshList")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "20")
    private Integer pageSize = 20;
}
