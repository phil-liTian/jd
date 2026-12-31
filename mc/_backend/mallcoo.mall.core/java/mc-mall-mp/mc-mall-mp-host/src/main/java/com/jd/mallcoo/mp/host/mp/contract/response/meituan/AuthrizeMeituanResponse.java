package com.jd.mallcoo.mp.host.mp.contract.response.meituan;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 授权美团响应
 * 对应 .NET MeituanController.AuthrizeMeituan 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "授权美团响应")
public class AuthrizeMeituanResponse {

    @Schema(description = "视图名称")
    private String viewName;

    @Schema(description = "授权结果消息，空字符串表示成功，非空表示错误信息")
    private String message;

    public static AuthrizeMeituanResponse success() {
        AuthrizeMeituanResponse response = new AuthrizeMeituanResponse();
        response.setViewName("AuthrizeMeituan");
        response.setMessage("");
        return response;
    }

    public static AuthrizeMeituanResponse fail(String message) {
        AuthrizeMeituanResponse response = new AuthrizeMeituanResponse();
        response.setViewName("AuthrizeMeituan");
        response.setMessage(message);
        return response;
    }
}
