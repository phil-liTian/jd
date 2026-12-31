package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.io.Serializable;

/**
 * 微信回调发券接口入参
 */
@Data
@Schema(description = "微信回调发券接口入参")
public class WXCallbackToSendCouponParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    @Schema(description = "商场ID【必传】")
    @JsonProperty("MallID")
    private Long mallID;

    /**
     * 微信带参二维码唯一ID【必传】
     */
    @Schema(description = "微信带参二维码唯一ID【必传】")
    @JsonProperty("QrID")
    private String qrID;

    /**
     * 扫码用户ID【必传】
     */
    @Schema(description = "扫码用户ID【必传】")
    @JsonProperty("UID")
    private Long uid;

    /**
     * 微信OpenID
     */
    @Schema(description = "微信OpenID")
    @JsonProperty("OpenID")
    private String openID;
}
