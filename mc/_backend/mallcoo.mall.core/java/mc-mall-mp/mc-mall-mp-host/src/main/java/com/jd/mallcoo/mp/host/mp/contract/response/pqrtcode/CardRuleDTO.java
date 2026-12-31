package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 卡券规则模型（小票修改页面用）
 * 对应 C#: CardVoucherRuleModel
 */
@Data
@Accessors(chain = true)
@Schema(description = "卡券规则模型")
public class CardRuleDTO {

    @Schema(description = "卡券类型描述")
    @JsonProperty("TypeDesc")
    private String typeDesc;

    @Schema(description = "规则编号")
    @JsonProperty("RuleNo")
    private String ruleNo;

    @Schema(description = "规则名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "核销方式")
    @JsonProperty("Verification")
    private Integer verification;
}
