package com.jd.mallcoo.tuan.task.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 支持的支付渠道信息
 */
@Schema(description = "支持的支付渠道信息")
public class SupportPayChannelModel {

    /**
     * 支付时显示的名称
     */
    @Schema(description = "支付时显示的名称")
    @JsonProperty("ChannelName")
    private String channelName;

    /**
     * 支付渠道值值
     */
    @Schema(description = "支付渠道值值")
    @JsonProperty("Channel")
    private Integer channel;

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }
}