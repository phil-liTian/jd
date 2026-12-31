package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 获取场次列表模型
 */
@Data
@Schema(description = "获取场次列表模型")
public class GetSessionListModel {

    /**
     * 场次ID
     */
    @JsonProperty("SessionID")
    @Schema(description = "场次ID")
    private Long sessionID;

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;

    /**
     * 场次开始时间
     */
    @JsonProperty("SessionStartTime")
    @Schema(description = "场次开始时间")
    private LocalDateTime sessionStartTime;

    /**
     * 场次结束时间
     */
    @JsonProperty("SessionEndTime")
    @Schema(description = "场次结束时间")
    private LocalDateTime sessionEndTime;
}
