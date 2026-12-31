package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 库存调整请求
 */
@Data
@Schema(description = "库存调整请求")
public class StockAdjustRequest {

    /** 券模板编码 */
    @Schema(description = "券模板编码", requiredMode = Schema.RequiredMode.REQUIRED)
    private String ruleNo;

    /** 库存数量（正整数） */
    @Schema(description = "库存数量（正整数）", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer quantity;

    /** 调整方式：1-新增 2-减少 */
    @Schema(description = "调整方式：1-新增 2-减少", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer adjustType;
}
