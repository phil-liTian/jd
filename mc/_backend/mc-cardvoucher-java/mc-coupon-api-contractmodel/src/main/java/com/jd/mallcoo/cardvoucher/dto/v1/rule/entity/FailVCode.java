package com.jd.mallcoo.cardvoucher.dto.v1.rule.entity;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 失败的第三方券码
 */
@Data
@Schema(description = "失败的第三方券码")
public class FailVCode implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码实体
     */
    @JsonProperty("VCode")
    @Schema(description = "券码实体")
    private VCode vCode;

    /**
     * 错误信息
     */
    @JsonProperty("Message")
    @Schema(description = "错误信息")
    private String message;
}
