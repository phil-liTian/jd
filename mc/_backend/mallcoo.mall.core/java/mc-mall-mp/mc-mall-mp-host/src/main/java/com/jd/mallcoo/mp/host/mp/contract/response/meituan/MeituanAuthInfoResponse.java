package com.jd.mallcoo.mp.host.mp.contract.response.meituan;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取美团授权信息响应
 * 对应 .NET MeituanController.GetAuthInfo 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取美团授权信息响应")
public class MeituanAuthInfoResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "商场ID")
    private Long mallId;

    @Schema(description = "是否已授权")
    private Boolean isAuthorized;

    @Schema(description = "授权信息")
    private String authInfo;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
