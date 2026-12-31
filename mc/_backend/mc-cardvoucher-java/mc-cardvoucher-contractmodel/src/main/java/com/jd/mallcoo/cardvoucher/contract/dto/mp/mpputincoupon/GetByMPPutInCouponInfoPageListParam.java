package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券详情集合分页查询接口参数
 */
@Data
@Schema(description = "后台发券详情集合分页查询接口参数")
public class GetByMPPutInCouponInfoPageListParam {

    private static final long serialVersionUID = 1L;

    @Schema(description = "数量")
    private Integer pageSize;

    @Schema(description = "页数")
    private Integer pageIndex;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long mppicrid;
}
