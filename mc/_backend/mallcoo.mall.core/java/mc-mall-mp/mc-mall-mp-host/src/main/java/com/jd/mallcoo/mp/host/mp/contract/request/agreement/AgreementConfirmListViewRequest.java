package com.jd.mallcoo.mp.host.mp.contract.request.agreement;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 协议确认列表视图请求
 */
@Data
@Schema(description = "协议确认列表视图请求")
public class AgreementConfirmListViewRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallId;

    @Schema(description = "用户ID")
    private Long userID;

    @Schema(description = "用户协议ID")
    private Long userAgreementID;

    @Schema(description = "JS回调函数")
    private String jsFunc;

    @Schema(description = "页码", example = "1")
    private Integer pageIndex = 1;

    @Schema(description = "页大小", example = "10")
    private Integer pageSize = 10;
}
