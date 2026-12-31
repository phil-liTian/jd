package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券保存-发放券信息（V2）
 */
@Data
@Schema(description = "发放券信息")
public class MPPutInCouponV2CouponDTO {

    @Schema(description = "券模板ID")
    private Long ruleId;

    @Schema(description = "券模板编号")
    private String ruleNo;

    @Schema(description = "券名称")
    private String name;

    @Schema(description = "本次投放量")
    private Integer issueCount;

    @Schema(description = "每人领取量")
    private Integer perUserLimit;
}
