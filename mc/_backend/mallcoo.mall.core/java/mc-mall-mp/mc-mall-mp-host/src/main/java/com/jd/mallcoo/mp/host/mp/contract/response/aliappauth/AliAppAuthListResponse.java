package com.jd.mallcoo.mp.host.mp.contract.response.aliappauth;

import com.jd.mallcoo.mp.common.client.opservice.dto.response.AppTypeModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付宝应用授权列表页面响应
 * 对应 .NET AliAppAuthController.AliAppAuthList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "支付宝应用授权列表页面响应")
public class AliAppAuthListResponse {

    @Schema(description = "应用类型列表")
    private List<AppTypeModel> appTypeModels;

    @Schema(description = "支付宝应用授权URL")
    private String alipayAppAuthorizationUrl;

    @Schema(description = "支付宝应用授权URL2")
    private String alipayAppAuthorizationUrl2;
}
