package com.jd.mallcoo.cardvoucher.contract.dto.mp.verification;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台核销前校验入参（V2）
 */
@Data
@Schema(description = "后台核销前校验入参（V2）")
public class CheckVCodeV2Request {

    @Schema(description = "券码", requiredMode = Schema.RequiredMode.REQUIRED)
    @JsonProperty("VCode")
    private String vCode;
}
