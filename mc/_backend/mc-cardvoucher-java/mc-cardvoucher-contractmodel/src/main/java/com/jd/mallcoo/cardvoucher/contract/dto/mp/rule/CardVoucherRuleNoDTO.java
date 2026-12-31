package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券模板编号查询入参
 */
@Data
@Schema(description = "券模板编号查询请求")
public class CardVoucherRuleNoDTO {

    /** 模板编号 */
    @Schema(description = "模板编号", required = true)
    private String ruleNo;
}