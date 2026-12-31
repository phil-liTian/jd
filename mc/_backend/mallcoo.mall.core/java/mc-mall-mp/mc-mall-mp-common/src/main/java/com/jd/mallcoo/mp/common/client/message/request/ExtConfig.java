package com.jd.mallcoo.mp.common.client.message.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

import java.time.LocalDateTime;

@Schema(description = "扩展配置")
public class ExtConfig {

    @JsonProperty("SendTime")
    @Schema(description = "期望发送时间，注意如果业务系统希望发送有时段要求，可以直接在消息中心新版配置")
    private LocalDateTime sendTime;

    public LocalDateTime getSendTime() {
        return sendTime;
    }

    public void setSendTime(LocalDateTime sendTime) {
        this.sendTime = sendTime;
    }
}
