package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 通过发券ID查询券模板信息参数
 */
@Data
@Schema(description = "通过发券ID查询券模板信息参数")
public class GetCardVoucherRuleBySCIIDParam {

    /**
     * 发券ID
     */
    @Schema(description = "发券ID")
    @JsonProperty("SCIID")
    private String SCIID;

    /**
     * 发券渠道 1：猫管家 2：小票二维码
     */
    @Schema(description = "发券渠道 1：猫管家 2：小票二维码")
    @JsonProperty("Type")
    private Integer Type;
}
