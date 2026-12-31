package com.jd.mallcoo.custom.contract.request.park;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 根据通道获取当前车辆信息请求
 */
public class GetNodeCarInfoRequest extends BaseMallIDRequest {

    @JsonProperty("ChannelId")
    @ApiModelProperty(value = "通道ID")
    private String channelId;

    @JsonProperty("Pid")
    @ApiModelProperty(value = "车场ID")
    private String pid;

    public String getChannelId() {
        return channelId;
    }

    public void setChannelId(String channelId) {
        this.channelId = channelId;
    }

    public String getPid() {
        return pid;
    }

    public void setPid(String pid) {
        this.pid = pid;
    }
}
