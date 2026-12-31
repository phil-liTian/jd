package com.jd.mallcoo.tuan.mp.core.client.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取商场平台支付渠道请求参数
 */
@Data
public class MallPlatformPayChannelRequest {
    /**
     * 应用类型（交易中心）
     */
    @JsonProperty("PayTarget")
    @Schema(description = "应用类型（交易中心）")
    private int payTarget;

    /**
     * 商场ID
     */
    @JsonProperty("MallId")
    @Schema(description = "商场ID")
    private long mallId;

    public MallPlatformPayChannelRequest(int payTarget, long mallId) {
        this.payTarget = payTarget;
        this.mallId = mallId;
    }
}
