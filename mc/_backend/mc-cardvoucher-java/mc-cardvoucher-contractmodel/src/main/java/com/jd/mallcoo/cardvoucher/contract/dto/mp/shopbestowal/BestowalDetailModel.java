package com.jd.mallcoo.cardvoucher.contract.dto.mp.shopbestowal;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 赠与明细
 */
@Data
public class BestowalDetailModel {

    /**
     * 要赠与的券模板ID【必填】
     */
    @JsonProperty("RuleID")
    @Schema(description = "要赠与的券模板ID【必填】")
    private Long ruleID;

    /**
     * 赠与数量【必填】
     */
    @JsonProperty("Count")
    @Schema(description = "赠与数量【必填】")
    private Integer count;
}
