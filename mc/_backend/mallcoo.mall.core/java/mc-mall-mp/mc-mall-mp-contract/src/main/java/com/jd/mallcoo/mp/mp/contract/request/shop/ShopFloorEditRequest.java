package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户楼层编辑请求DTO
 * 对应 .NET ShopController.DoEditShopFloor
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户楼层编辑请求")
public class ShopFloorEditRequest {

    @Schema(description = "表单信息（JSON格式的商户基本信息）", required = true)
    private String formInfo;

    @Schema(description = "商户楼层信息（JSON格式）", required = true)
    private String shopFloorInfo;

    @Schema(description = "删除的位置信息（JSON格式）", required = true)
    private String deleteLocInfo;
}
