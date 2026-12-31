package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存商户配置请求DTO
 * 对应 .NET ShopController.SaveShopConfig
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存商户配置请求")
public class SaveShopConfigRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallID;

    @Schema(description = "数据（JSON格式的ShopCollate列表）", required = true)
    private String data;

    @Schema(description = "是否启用品牌墙", required = true)
    private Boolean isBranWallEnable;

    @Schema(description = "推荐商户列表（逗号分隔的ID）")
    private String recommendShopList;

    @Schema(description = "品牌墙图片")
    private String branWallPhoto;

    @Schema(description = "商户列表展示类型", required = true)
    private String shopListDisplayType;
}
