package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券模板列表响应（含分页数据）
 */
@Data
@Schema(description = "券模板列表响应")
public class CardVoucherRuleV2ListResponse {

    @Schema(description = "模板列表")
    private List<CardVoucherRuleV2ListItemDTO> list;

    @Schema(description = "总数量")
    private long total;
}