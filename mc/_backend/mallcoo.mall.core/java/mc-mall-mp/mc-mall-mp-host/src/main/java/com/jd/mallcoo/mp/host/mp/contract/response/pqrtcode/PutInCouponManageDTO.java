package com.jd.mallcoo.mp.host.mp.contract.response.pqrtcode;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 投放实体（小票修改页面用）
 * 对应 C#: PutInCouponManageModel
 */
@Data
@Accessors(chain = true)
@Schema(description = "投放实体")
public class PutInCouponManageDTO {

    @Schema(description = "投放库存")
    @JsonProperty("StoreCount")
    private Integer storeCount;

    @Schema(description = "投放库存剩余")
    @JsonProperty("StoreOverGount")
    private Integer storeOverGount;

    @Schema(description = "每人最多领取数量")
    @JsonProperty("EPMaxGet")
    private Integer epMaxGet;

    @Schema(description = "卡券模板ID")
    @JsonProperty("CardVoucherRuleID")
    private Long cardVoucherRuleID;
}
