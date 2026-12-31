package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请中活动请求")
public class InvitingActivityRequest {
    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 邀请活动ID
     */
    @JsonProperty("InviteID")
    @Schema(description = "邀请活动ID")
    private Long inviteID;

    @JsonProperty("ActivityType")
    @Schema(description = "活动类型")
    private Integer activityType;
}