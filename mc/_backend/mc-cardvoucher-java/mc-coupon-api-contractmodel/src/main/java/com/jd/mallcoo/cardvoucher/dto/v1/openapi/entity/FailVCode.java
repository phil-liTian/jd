package com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 失败的第三方券码
 */
@Data
public class FailVCode {

    @JsonProperty("VCode")
    @Schema(description = "券码")
    private VCode vCode;

    /**
     * 错误信息
     */
    @JsonProperty("Message")
    @Schema(description = "错误信息")
    private String message;
}
