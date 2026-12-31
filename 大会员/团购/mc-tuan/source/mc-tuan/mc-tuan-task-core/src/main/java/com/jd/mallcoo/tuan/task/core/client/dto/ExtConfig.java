package com.jd.mallcoo.tuan.task.core.client.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 额外扩展配置
 */
@Data
public class ExtConfig {
    /**
     * 期望发送时间 注意如果业务系统希望发送有时段要求，可以直接在消息中心新版配置
     */
    @JsonProperty("SendTime")
    @Schema(description = "期望发送时间 注意如果业务系统希望发送有时段要求，可以直接在消息中心新版配置")
    private LocalDateTime sendTime;
}
