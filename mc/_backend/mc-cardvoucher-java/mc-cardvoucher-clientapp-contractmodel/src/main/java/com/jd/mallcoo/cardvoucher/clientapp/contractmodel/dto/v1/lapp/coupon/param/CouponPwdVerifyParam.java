package com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappBasePagingParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

/**
 * 券核销条件
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class CouponPwdVerifyParam extends LappBasePagingParam {

    /**
     * 商场ID
     */
    @JsonProperty("mallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 验证码
     */
    @JsonProperty("vcode")
    @Schema(description = "验证码")
    private String vcode;

    /**
     * 核销口令
     */
    @JsonProperty("pwd")
    @Schema(description = "核销口令")
    private String pwd;

    /**
     * 变更平台
     */
    @JsonProperty("ChangeChannel")
    @Schema(description = "变更平台")
    private Integer changeChannel;
}
