package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券信息
 */
@Data
public class CouponCardVoucherRuleSearchParam {

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 参与商家ID集合（核销商户）
     */
    @JsonProperty("JoinShopIDList")
    @Schema(description = "参与商家ID集合（核销商户）")
    private List<Long> joinShopIDList;
}
