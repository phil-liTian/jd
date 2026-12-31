package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.tuan.mp.core.client.dto.MallPlatformPayChannelModel;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取商场平台支付渠道结果
 */
@Data
public class MallPlatformPayChannelResult {
    /**
     * 商场Id
     */
    @JsonProperty("MallId")
    @Schema(description = "商场Id")
    private long mallId;

    /**
     * 商场平台支付渠道明细
     */
    @JsonProperty("PlatformPayChannelList")
    @Schema(description = "商场平台支付渠道明细")
    private List<MallPlatformPayChannelModel> platformPayChannelList;
}
