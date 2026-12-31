package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 导入投放点数据项
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Schema(description = "导入投放点数据项")
public class DeliveryImportItem {

    @Schema(description = "商户ID")
    private String shopId;

    @Schema(description = "投放名称")
    private String deliveryName;

    @Schema(description = "投放数量")
    private String deliveryCount;
}
