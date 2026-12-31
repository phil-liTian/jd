package com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 券生命周期查询响应
 */
@Data
@Schema(description = "券生命周期查询响应")
public class CouponLifeCycleResponse {

    @Schema(description = "券渠道")
    private String thirdPartyID;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "券模板编码")
    private String ruleNo;

    @Schema(description = "券码")
    private String vCode;

    @Schema(description = "券类型")
    private int type;

    @Schema(description = "券使用状态")
    private int useState;

    @Schema(description = "生命周期列表")
    private List<CouponLifeCycleItemDTO> lifeCycleList;
}
