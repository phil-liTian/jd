package com.jd.mallcoo.cardvoucher.dto.v1.openapi.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 券码Model - 批量核销用
 */
@Data
@Schema(description = "券码Model - 批量核销用")
public class BatchUseCouponIn implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 券码【必填】
     */
    @Schema(description = "券码【必填】")
    @JsonProperty("VCode")
    private String vCode;
}
