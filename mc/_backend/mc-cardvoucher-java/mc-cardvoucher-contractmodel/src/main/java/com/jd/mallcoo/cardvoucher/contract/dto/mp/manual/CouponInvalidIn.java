package com.jd.mallcoo.cardvoucher.contract.dto.mp.manual;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券批量作废导入 实体
 */
@Data
@Schema(description = "券批量作废导入实体")
public class CouponInvalidIn {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;
}
