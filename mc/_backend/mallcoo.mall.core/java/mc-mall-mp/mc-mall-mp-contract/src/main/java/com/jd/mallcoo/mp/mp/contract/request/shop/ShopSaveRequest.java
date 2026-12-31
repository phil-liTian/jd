package com.jd.mallcoo.mp.mp.contract.request.shop;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商户保存请求DTO
 * 对应 .NET ShopController.DoEdit
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商户保存请求")
public class ShopSaveRequest {

    @Schema(description = "表单信息（JSON格式的商户信息）", required = true)
    private String formInfo;

    @Schema(description = "商户楼层字符串", required = true)
    private String shopFloorString;

    @Schema(description = "是否商场地图", required = true)
    private Boolean isMallMap;

    @Schema(description = "描述", required = true)
    private String desc;
}
