package com.jd.mallcoo.mp.host.mp.contract.request.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 编辑支付宝应用授权请求
 * 对应 .NET AliAppAuthController.AliAppAuthEdit 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "编辑支付宝应用授权请求")
public class AliAppAuthEditRequest {

    @Schema(description = "授权ID")
    private Long id;

    @Schema(description = "商场ID")
    private Long mallID;
}
