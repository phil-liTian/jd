package com.jd.mallcoo.tuan.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 查询平台收款账号实体
 */
@Data
public class PlatformMallPayAccountModel {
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

    /**
     * 支付渠道
     */
    @JsonProperty("Channel")
    @Schema(description = "支付渠道")
    private int channel;

    /**
     * 进件渠道 1：微信电商收付通， 6：微信商圈收付通
     */
    @JsonProperty("ApplyChannel")
    @Schema(description = "进件渠道 1：微信电商收付通， 6：微信商圈收付通")
    private int applyChannel;
}
