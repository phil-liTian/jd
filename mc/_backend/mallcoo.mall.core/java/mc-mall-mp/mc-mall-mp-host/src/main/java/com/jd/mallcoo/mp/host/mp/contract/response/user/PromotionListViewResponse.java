package com.jd.mallcoo.mp.host.mp.contract.response.user;

import com.jd.mallcoo.mp.mp.contract.response.user.PromotionDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 优惠活动列表视图响应
 */
@Data
@Schema(description = "优惠活动列表视图响应")
public class PromotionListViewResponse {

    @Schema(description = "优惠列表")
    private List<PromotionDTO> promotionList;

    @Schema(description = "总记录数")
    private Long total;

    @Schema(description = "页码")
    private Integer pageIndex;

    @Schema(description = "页大小")
    private Integer pageSize;
}
