package com.jd.mallcoo.mp.mp.contract.response.shop;

import com.jd.mallcoo.mp.mp.contract.response.mall.MallConfigDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商户配置页面响应DTO
 * 对应 .NET ShopController.ShopConfig
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户配置页面响应")
public class ShopConfigResponse {

    @Schema(description = "商场配置")
    private MallConfigDTO mallConfig;

    @Schema(description = "商户列表")
    private List<ShopSimpleDto> shopList;
}
