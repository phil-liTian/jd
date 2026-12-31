package com.jd.mallcoo.mp.mp.contract.request.shop;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 修改商户状态请求DTO
 * 对应 UpdateShopStatus, UpdateShopShelfOff, FrozenShop, ChangeStatus, ChangeRank
 *
 * @author mallcoo
 */
@Data
@Schema(description = "修改商户状态请求")
public class UpdateShopStatusRequest {

    @Schema(description = "商场ID", required = true)
    private Long mallid;

    @Schema(description = "商户ID", required = true)
    private Long shopid;

    @Schema(description = "状态", example = "1")
    private Integer status;

    @Schema(description = "展示状态（下架）", example = "false")
    private Boolean shelfOff;

    @Schema(description = "权重", example = "100")
    private Integer rank;

    @Schema(description = "商户ID列表（批量操作）")
    private java.util.List<Long> sid;
}
