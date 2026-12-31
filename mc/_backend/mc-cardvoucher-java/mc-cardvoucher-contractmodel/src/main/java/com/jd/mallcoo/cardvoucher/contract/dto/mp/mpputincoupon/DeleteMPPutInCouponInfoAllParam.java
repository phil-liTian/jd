package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除所有【后台发券模板ID】下的投放用户信息接口参数
 */
@Data
@Schema(description = "删除所有【后台发券模板ID】下的投放用户信息接口参数")
public class DeleteMPPutInCouponInfoAllParam {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long MPPICRID;

    /**
     * 标题
     */
    @Schema(description = "标题")
    @JsonProperty("Title")
    private String Title;
}
