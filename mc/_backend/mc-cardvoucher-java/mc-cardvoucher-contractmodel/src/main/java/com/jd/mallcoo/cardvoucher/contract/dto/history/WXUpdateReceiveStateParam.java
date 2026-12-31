package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信修改领取状态
 */
@Data
public class WXUpdateReceiveStateParam {

    /**
     * VCode
     */
    @JsonProperty("vcode")
    @Schema(description = "VCode")
    private String vcode;

    /**
     * 微信card_id
     */
    @JsonProperty("wxCardID")
    @Schema(description = "微信card_id")
    private String wxCardID;

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
