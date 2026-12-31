package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 同步商户业态请求DTO
 * 对应 .NET ShopController.SyncShopCategory
 *
 * @author mallcoo
 */
@Data
@Schema(description = "同步商户业态请求")
public class SyncShopCategoryRequest {

    @Schema(description = "商场ID（源商场，同步该商场的业态到当前商场）")
    private Long categoryMall;
}
