package com.jd.mallcoo.cardvoucher.contract.dto.api.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BaseParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.io.Serializable;

/**
 * 扫二维码码回调猫管家2.0接口入参
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "扫二维码码回调猫管家2.0接口入参")
public class CallbackToCatManagerParam extends BaseParam implements Serializable {

    private static final long serialVersionUID = 1L;

    /**
     * 商场ID【必传】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【必传】")
    private Long mallID;

    /**
     * 微信带参二维码唯一ID【必传】
     */
    @JsonProperty("QrID")
    @Schema(description = "微信带参二维码唯一ID【必传】")
    private String qrID;

    /**
     * 扫码用户ID【必传】
     */
    @JsonProperty("UID")
    @Schema(description = "扫码用户ID【必传】")
    private Long uid;

    /**
     * 微信OpenID
     */
    @JsonProperty("OpenID")
    @Schema(description = "微信OpenID")
    private String openID;
}
