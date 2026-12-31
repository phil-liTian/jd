package com.jd.mallcoo.mp.host.mp.contract.response.cmbchina;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取招商银行授权信息响应
 * 对应 .NET CmbchinaController.GetAuthInfo 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取招商银行授权信息响应")
public class CmbchinaAuthInfoResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallId;

    @JsonProperty("IsAuthorized")
    @Schema(description = "是否已授权")
    private Boolean isAuthorized;

    @Schema(description = "授权信息")
    private String authInfo;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
