package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.io.Serializable;

/**
 * 根据投放ID获取券模板规则参数
 */
@Data
public class GetCardVoucherRuleBySCIIDParam implements Serializable {
    private static final long serialVersionUID = 1L;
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
