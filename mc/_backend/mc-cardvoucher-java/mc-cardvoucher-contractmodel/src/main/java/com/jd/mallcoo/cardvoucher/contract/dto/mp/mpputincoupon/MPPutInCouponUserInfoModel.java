package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 后台券发放导入数据实体
 */
@Data
@Schema(description = "后台券发放导入数据实体")
public class MPPutInCouponUserInfoModel implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 用户ID
     */
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 手机号码
     */
    @Schema(description = "手机号码")
    private String phoneNumber;

    /**
     * 会员卡号
     */
    @Schema(description = "会员卡号")
    private String cardNumber;
}
