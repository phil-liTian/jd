package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * V2 减少第三方 VCode 库存请求
 */
@Data
@Schema(description = "减少第三方VCode库存请求")
public class LessenStoreCountV2Request {

    @Schema(description = "券模板编码", requiredMode = Schema.RequiredMode.REQUIRED)
    private String ruleNo;

    @Schema(description = "减少数量（正整数）", requiredMode = Schema.RequiredMode.REQUIRED)
    private Integer count;
}
