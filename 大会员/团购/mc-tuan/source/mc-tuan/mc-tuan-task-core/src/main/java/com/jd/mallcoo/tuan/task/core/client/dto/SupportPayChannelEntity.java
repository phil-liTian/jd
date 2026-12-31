package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 支持的支付渠道信息
 */
public class SupportPayChannelEntity {

    /**
     * 支付时显示的名称
     */
    @Schema(description = "支付时显示的名称")
    @JsonProperty("ChannelName")
    private String channelName;

    /**
     * 支付图标
     */
    @Schema(description = "支付图标")
    @JsonProperty("IconUrl")
    private String iconUrl;

    /**
     * 英文简写
     */
    @Schema(description = "英文简写")
    @JsonProperty("EnName")
    private String enName;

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

    public String getIconUrl() {
        return iconUrl;
    }

    public void setIconUrl(String iconUrl) {
        this.iconUrl = iconUrl;
    }

    public String getEnName() {
        return enName;
    }

    public void setEnName(String enName) {
        this.enName = enName;
    }

    public Integer getChannel() {
        return channel;
    }

    public void setChannel(Integer channel) {
        this.channel = channel;
    }
}