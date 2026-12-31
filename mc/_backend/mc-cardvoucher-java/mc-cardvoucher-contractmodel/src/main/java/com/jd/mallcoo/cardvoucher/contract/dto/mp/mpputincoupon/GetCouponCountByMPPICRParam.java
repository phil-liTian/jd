package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取后台发券任务将要发放的券数量 入参DTO
 */
@Data
@Schema(description = "获取后台发券任务将要发放的券数量 入参DTO")
public class GetCouponCountByMPPICRParam {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long mppicrid;
}
