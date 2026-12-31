package com.jd.mallcoo.mp.mp.contract.pqr;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * PQR链接模型
 */
@Data
@Schema(description = "PQR链接模型")
public class PQRLinkModel {

    /**
     * 跳转到url
     */
    @JsonProperty("Url")
    @Schema(description = "跳转到url")
    private String url;
}
