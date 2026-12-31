package com.jd.mallcoo.custom.mp.contract.dto.zhaoshang;

import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * @author liuxiaoqing45
 * @date 2025-04-23
 */
public class BaseDoorConfigDto {
    /**
     * ID
     */
    @JsonProperty("Id")
    private  int id;
    /**
     * 通道名称
     */
    @JsonProperty("ChannelName")
    private String channelName;

    public int getId() {
        return id;
    }

    public void setId(int id) {
        this.id = id;
    }

    public String getChannelName() {
        return channelName;
    }

    public void setChannelName(String channelName) {
        this.channelName = channelName;
    }
}
