package com.jd.mallcoo.mp.mp.contract.pqr;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * PQR链接请求
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "PQR链接请求")
public class PQRLinkRequest extends RequestModel {

    /**
     * 投放点ID
     */
    @JsonProperty("LocationID")
    @Schema(description = "投放点ID")
    private String locationID;

    /**
     * 小程序OpenID
     */
    @JsonProperty("MiniProgramOpenID")
    @Schema(description = "小程序OpenID")
    private String miniProgramOpenID;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;
}
