package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存商户分享配置请求DTO
 * 对应 .NET ShopController.SaveShopShareConfig
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存商户分享配置请求")
public class SaveShopShareConfigRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "商户ID", required = true)
    private Long shopID;

    @Schema(description = "分享配置数据（JSON格式）", required = true)
    private String data;
}
