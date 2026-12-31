package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 撤销核销前校验入参（V2）
 */
@Data
@Schema(description = "撤销核销前校验入参（V2）")
public class CheckCouponV2Request {

    @Schema(description = "券码", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("VCode")
    private String vCode;
}
