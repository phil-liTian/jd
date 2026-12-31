package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 小票阈值DTO
 */
@Data
@Schema(description = "小票阈值")
public class InvoiceThresholdDataDTO {

    @JsonProperty("Key")
    @Schema(description = "字段类型")
    private String key;

    @JsonProperty("Name")
    @Schema(description = "字段名称")
    private String name;

    @JsonProperty("Confidence")
    @Schema(description = "置信度")
    private Integer confidence;
}