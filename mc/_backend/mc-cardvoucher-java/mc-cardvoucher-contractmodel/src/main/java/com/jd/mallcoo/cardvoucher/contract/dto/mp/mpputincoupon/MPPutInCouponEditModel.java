package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 后台发券Model（只给第三方后台发券使用）
 */
@Data
@Schema(description = "后台发券Model（只给第三方后台发券使用）")
public class MPPutInCouponEditModel {

    /**
     * 后台发券模板ID
     */
    @JsonProperty("MpPutInCouponRuleID")
    @Schema(description = "后台发券模板ID")
    private Long mpPutInCouponRuleID;

    /**
     * 后台发券Title
     */
    @JsonProperty("Title")
    @Schema(description = "后台发券Title")
    private String title;

    /**
     * 后台发券，需要发送的用户数量
     */
    @JsonProperty("MpPutInCouponInfoCount")
    @Schema(description = "后台发券，需要发送的用户数量")
    private Integer mpPutInCouponInfoCount;

    /**
     * 第三方调用后台发券类型
     *
     * <p>枚举类型: MpPutInCouponType</p>
     */
    @JsonProperty("ThirdType")
    @Schema(description = "第三方调用后台发券类型")
    private Integer thirdType;

    /**
     * 当前后台发券的状态
     *
     * <p>枚举类型: MPPutInState</p>
     */
    @JsonProperty("state")
    @Schema(description = "当前后台发券的状态")
    private Integer state;
}
