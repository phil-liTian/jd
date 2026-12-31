package com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取券模板状态参数
 */
@Data
@Schema(description = "获取券模板状态参数")
public class GetCouponRuleStateParam {

    /**
     * 商场ID
     */
    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long MallID;

    /**
     * 卡券模板ID
     */
    @Schema(description = "卡券模板ID")
    @JsonProperty("CardVoucherRuleID")
    private Long CardVoucherRuleID;
}
