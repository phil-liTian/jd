package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 修改用户信息请求
 */
@Data
@Schema(description = "修改用户信息请求")
public class ChangeUserInfoRequest extends BaseRequest {

    /**
     * 活动ID
     */
    @JsonProperty("ActivityID")
    @Schema(description = "活动ID")
    private Long activityID;
}
