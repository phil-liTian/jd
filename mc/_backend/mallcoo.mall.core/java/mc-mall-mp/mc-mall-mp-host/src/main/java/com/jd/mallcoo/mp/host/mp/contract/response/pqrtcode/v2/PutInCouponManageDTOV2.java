package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode.v2;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 投放实体V2 DTO（小票修改页面用）
 * 小驼峰命名，无 PascalCase @JsonProperty
 *
 * @author mallcoo
 * @since 2026-09-28
 */
@Data
@Accessors(chain = true)
@Schema(description = "投放实体")
public class PutInCouponManageDTOV2 {

    @Schema(description = "投放库存")
    private Integer storeCount;

    @Schema(description = "投放库存剩余")
    private Integer storeOverGount;

    @Schema(description = "每人最多领取数量")
    private Integer epMaxGet;

    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleId;
}
