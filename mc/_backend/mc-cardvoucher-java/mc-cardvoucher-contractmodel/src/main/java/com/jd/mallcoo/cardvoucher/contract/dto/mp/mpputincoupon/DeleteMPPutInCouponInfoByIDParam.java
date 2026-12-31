package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 删除单个投放用户信息接口参数
 */
@Data
public class DeleteMPPutInCouponInfoByIDParam {

    /**
     * 后台发券详情ID
     *
     * @deprecated 没用，一个用户可能会对应多个发券详情ID
     */
    @Deprecated
    @JsonProperty("MPPICIID")
    @Schema(description = "后台发券详情ID (已废弃：没用，一个用户可能会对应多个发券详情ID)")
    private Long mppiciid;

    /**
     * 后台发券任务ID
     */
    @JsonProperty("MPPICRID")
    @Schema(description = "后台发券任务ID")
    private Long mppicrid;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Schema(description = "用户ID")
    private Long userID;

    /**
     * 手机号码
     */
    @JsonProperty("PhoneNumber")
    @Schema(description = "手机号码")
    private String phoneNumber;

    /**
     * 会员卡号
     */
    @JsonProperty("CardNumber")
    @Schema(description = "会员卡号")
    private String cardNumber;
}
