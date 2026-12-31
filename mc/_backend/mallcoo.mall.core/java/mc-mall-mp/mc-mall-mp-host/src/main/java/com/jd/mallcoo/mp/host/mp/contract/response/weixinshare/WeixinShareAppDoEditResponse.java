package com.jd.mallcoo.mp.host.mp.contract.response.weixinshare;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信分享应用编辑操作响应
 */
@Data
@Schema(description = "微信分享应用编辑操作响应")
public class WeixinShareAppDoEditResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;

    public static WeixinShareAppDoEditResponse success() {
        WeixinShareAppDoEditResponse response = new WeixinShareAppDoEditResponse();
        response.setSuccess(true);
        response.setErr("");
        return response;
    }

    public static WeixinShareAppDoEditResponse fail(String message) {
        WeixinShareAppDoEditResponse response = new WeixinShareAppDoEditResponse();
        response.setSuccess(false);
        response.setErr(message);
        return response;
    }
}
