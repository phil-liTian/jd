package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取场次列表请求
 */
@Data
@Schema(description = "获取场次列表请求")
public class GetSessionListRequest extends BaseRequest {

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;
}
