package com.jd.mallcoo.tuan.mp.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 商场平台支付账号返回参数
 */
@Data
public class MallPlatformPayAccountModel {
    /**
     * 商户Id
     */
    @JsonProperty("MchId")
    @Schema(description = "商户Id")
    private long mchId;

    /**
     * 渠道商户号
     */
    @JsonProperty("ChannelMchNo")
    @Schema(description = "渠道商户号")
    private String channelMchNo;
}
