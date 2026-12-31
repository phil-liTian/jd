package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 电子印章核销详情
 */
@Data
public class ElectronicSealUseIn {

    /**
     * 券码【必填】
     */
    @JsonProperty("VCode")
    @Schema(description = "券码【必填】")
    private String vcode;
}
