package com.jd.mallcoo.mp.host.mp.contract.request.aliappauth;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 支付宝应用授权列表页面请求
 * 对应 .NET AliAppAuthController.AliAppAuthList 请求参数
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝应用授权列表页面请求")
public class AliAppAuthListRequest {

    @Schema(description = "商场ID")
    private Long mallID;
}
