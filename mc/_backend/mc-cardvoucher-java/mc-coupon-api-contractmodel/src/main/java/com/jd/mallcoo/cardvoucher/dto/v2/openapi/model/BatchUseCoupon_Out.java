package com.jd.mallcoo.cardvoucher.dto.v2.openapi.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;

import java.time.LocalDateTime;

/**
 * 批量核销卡券返回券明细Model
 */
@Data
@Schema(description = "批量核销卡券返回券明细Model")
public class BatchUseCoupon_Out {

    /**
     * 券码
     */
    @JsonProperty("VCode")
    @Schema(description = "券码")
    private String vCode;

    /**
     * 核销时间
     */
    @JsonProperty("OperatorTime")
    @Schema(description = "核销时间")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTime;

    /**
     * 核销结果代码
     */
    @JsonProperty("Code")
    @Schema(description = "核销结果代码")
    private Integer code;

    /**
     * 核销结果描述
     */
    @JsonProperty("CodeMsg")
    @Schema(description = "核销结果描述")
    private String codeMsg;
}
