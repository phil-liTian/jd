package com.jd.mallcoo.tuan.mp.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 支付平台支付账号查询实体
 */
@Data
public class MallPlatformPayChannelModel {
    /**
     * 支付渠道
     */
    @JsonProperty("Channel")
    @Schema(description = "支付渠道")
    private int channel;

    /**
     * 来源
     */
    @JsonProperty("DataSource")
    @Schema(description = "来源")
    private List<Integer> dataSource;

    /**
     * 支付平台
     */
    @JsonProperty("PayPlatform")
    @Schema(description = "支付平台")
    private List<Integer> payPlatform;

    /**
     * 支持的应用类型列表
     */
    @JsonProperty("PayTargetList")
    @Schema(description = "支持的应用类型列表")
    private List<Integer> payTargetList;
}
