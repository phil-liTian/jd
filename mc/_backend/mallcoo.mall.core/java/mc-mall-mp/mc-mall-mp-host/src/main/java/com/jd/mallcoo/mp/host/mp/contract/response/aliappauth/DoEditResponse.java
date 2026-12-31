package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存支付宝应用授权响应
 * 对应 .NET AliAppAuthController.DoEdit 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存支付宝应用授权响应")
public class DoEditResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "错误信息")
    private String err;
}
