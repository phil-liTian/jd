package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 卡券规则V2 DTO（小票修改页面用）
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Accessors(chain = true)
@Schema(description = "卡券规则模型")
public class CardRuleDTOV2 {

    @Schema(description = "卡券类型描述")
    private String typeDesc;

    @Schema(description = "规则编号")
    private String ruleNo;

    @Schema(description = "规则名称")
    private String name;

    @Schema(description = "核销方式")
    private Integer verification;
}
