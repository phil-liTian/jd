package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 校验VCode接口参数
 */
@Data
public class CheckVCodeParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 商户ID
     */
    @JsonProperty("shopID")
    @Schema(description = "商户ID")
    private Long shopID;

    /**
     * VCdoe(验证码)
     */
    @JsonProperty("vcode")
    @Schema(description = "VCdoe(验证码)")
    private String vcode;
}
