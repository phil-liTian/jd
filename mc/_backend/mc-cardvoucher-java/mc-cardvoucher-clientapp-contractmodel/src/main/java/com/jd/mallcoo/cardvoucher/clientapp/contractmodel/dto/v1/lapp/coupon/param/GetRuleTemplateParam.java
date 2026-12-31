package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 获取券规则展示模板数据
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class GetRuleTemplateParam extends LappBaseParam {

    /**
     * 券规则ID【与 PICMID 二选一】
     */
    @JsonProperty("RuleID")
    @Schema(description = "券规则ID【与 PICMID 二选一】")
    private Long ruleID;

    /**
     * 投放ID【与 RuleID 二选一】
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID【与 RuleID 二选一】")
    private Long picmid;
}
