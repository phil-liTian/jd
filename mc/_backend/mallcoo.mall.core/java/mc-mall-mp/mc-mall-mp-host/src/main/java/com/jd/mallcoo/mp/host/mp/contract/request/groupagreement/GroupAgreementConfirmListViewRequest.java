package com.jd.mallcoo.mp.host.mp.contract.request.groupagreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 集团协议确认列表视图请求
 */
@Data
@Schema(description = "集团协议确认列表视图请求")
public class GroupAgreementConfirmListViewRequest {

    @Schema(description = "集团ID", required = true)
    private Long mgroupId;

    @Schema(description = "用户ID")
    private Long userId;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
