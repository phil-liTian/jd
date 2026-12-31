package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除单个券模板投放数据接口参数
 */
@Data
@Schema(description = "删除单个券模板投放数据接口参数")
public class DeleteCouponRulePutInParam {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long MPPICRID;

    /**
     * 投放ID
     */
    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private Long PICMID;
}
