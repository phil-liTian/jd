package com.jd.mallcoo.cardvoucher.contract.dto.mp.rule;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 券模板审核操作 DTO（提交审核 / 撤销审核）
 */
@Data
@Schema(description = "券模板审核操作请求")
public class CardVoucherAuditDTO {

    /** 模板编号 */
    @Schema(description = "模板编号", required = true)
    private String ruleNo;
}