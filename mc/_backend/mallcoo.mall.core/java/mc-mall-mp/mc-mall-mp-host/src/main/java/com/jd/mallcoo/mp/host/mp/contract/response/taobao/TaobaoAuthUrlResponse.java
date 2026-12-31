package com.jd.mallcoo.mp.host.mp.contract.response.taobao;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取淘宝授权URL响应
 * 对应 .NET TaobaoController.GetAuthUrl 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取淘宝授权URL响应")
public class TaobaoAuthUrlResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "授权URL")
    private String authUrl;

    @Schema(description = "授权状态码")
    private String state;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
