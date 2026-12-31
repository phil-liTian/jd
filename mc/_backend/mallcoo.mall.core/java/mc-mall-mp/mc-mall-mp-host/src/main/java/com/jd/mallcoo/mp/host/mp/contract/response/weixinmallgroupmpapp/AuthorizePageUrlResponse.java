package com.jd.mallcoo.mp.host.mp.contract.response.weixinmallgroupmpapp;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取微信后台授权页面URL响应
 * 对应 .NET WeixinMallGroupMpAppController.GetWeixinMpAuthorizePageUrl 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取微信后台授权页面URL响应")
public class AuthorizePageUrlResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "授权页面URL")
    private String authorizePageUrl;

    @Schema(description = "结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    @Schema(description = "是否成功")
    private Boolean success;
}
