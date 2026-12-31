package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Collections;
import java.util.List;

/**
 * 选券组件分页响应（V2）
 */
@Data
@Schema(description = "选券组件分页响应")
public class CardVoucherRuleV2SelectResponse {

    @Schema(description = "列表")
    private List<CardVoucherRuleV2SelectItemDTO> list = Collections.emptyList();

    @Schema(description = "总数量")
    private long total;
}
