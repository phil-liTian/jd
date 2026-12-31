package com.jd.mallcoo.mp.mp.contract.response.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户分享配置响应DTO
 * 对应 .NET ShopController.ShopShareConfig
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户分享配置响应")
public class ShopShareConfigResponse {

    @Schema(description = "商户配置")
    private ShopConfigDetailDto shopConfig;
}
