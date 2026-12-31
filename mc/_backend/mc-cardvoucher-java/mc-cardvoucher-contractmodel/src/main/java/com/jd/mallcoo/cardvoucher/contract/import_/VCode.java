package com.jd.mallcoo.cardvoucher.contract.import_;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 第三方验证码
 */
@Data
@Schema(description = "第三方验证码")
public class VCode implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 验证码
     */
    @JsonProperty("Code")
    @Schema(description = "验证码")
    private String code;
}
