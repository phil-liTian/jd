package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Collections;
import java.util.List;

/**
 * 后台发券模板分页列表响应
 */
@Data
@Schema(description = "后台发券模板分页列表响应")
public class MPPutInCouponRulePageListResponse {

    @Schema(description = "列表")
    private List<MPPutInCouponRulePageListItemDTO> list = Collections.emptyList();

    @Schema(description = "总数量")
    private long count;
}
