package com.jd.mallcoo.cardvoucher.dto.v1.putin.model;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 卡券投放
 */
@Data
@Schema(description = "卡券投放")
public class PutInEntity {

    /**
     * 卡券ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券ID")
    private Long cardVoucherRuleID;

    /**
     * 投放ID
     */
    @JsonProperty("PutInID")
    @Schema(description = "投放ID")
    private Long putInID;
}
