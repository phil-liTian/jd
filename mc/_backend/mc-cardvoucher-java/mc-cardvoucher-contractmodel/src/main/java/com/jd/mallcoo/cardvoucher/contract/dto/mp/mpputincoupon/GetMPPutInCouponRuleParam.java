package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询后台发券模板接口参数
 */
@Data
@Schema(description = "查询后台发券模板接口参数")
public class GetMPPutInCouponRuleParam {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long mppicrid;
}
