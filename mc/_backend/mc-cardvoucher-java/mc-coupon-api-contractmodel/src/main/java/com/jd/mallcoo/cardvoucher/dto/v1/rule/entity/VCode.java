package com.jd.mallcoo.cardvoucher.dto.v1.rule.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 第三方券码
 */
@Data
@Schema(description = "第三方券码")
public class VCode implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码
     */
    @JsonProperty("Code")
    @Schema(description = "券码")
    private String code;
}
