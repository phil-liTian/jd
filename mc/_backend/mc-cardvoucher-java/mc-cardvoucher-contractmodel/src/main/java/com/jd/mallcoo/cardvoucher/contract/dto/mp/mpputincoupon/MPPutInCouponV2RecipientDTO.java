package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券保存-投放对象（V2）
 */
@Data
@Schema(description = "投放对象")
public class MPPutInCouponV2RecipientDTO {

    @Schema(description = "用户ID")
    private Long userId;

    @Schema(description = "手机号码")
    private String mobile;

    @Schema(description = "会员卡号")
    private String memberNo;
}
