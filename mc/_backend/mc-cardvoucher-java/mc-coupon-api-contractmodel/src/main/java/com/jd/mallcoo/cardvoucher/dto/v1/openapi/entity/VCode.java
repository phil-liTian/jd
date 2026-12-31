package com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 第三方券码
 */
@Data
public class VCode {

    @JsonProperty("Code")
    @Schema(description = "券码")
    private String code;
}
