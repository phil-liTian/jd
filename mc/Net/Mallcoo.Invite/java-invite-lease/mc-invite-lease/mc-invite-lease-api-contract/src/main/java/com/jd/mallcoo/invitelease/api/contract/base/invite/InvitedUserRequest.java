package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取被邀请用户基础信息
 */
@Data
@Schema(description = "被邀请用户请求")
public class InvitedUserRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("InvitedUID")
    @Schema(description = "被邀请用户ID")
    private Long invitedUID;

    @JsonProperty("ActivityType")
    @Schema(description = "活动类型")
    private Integer activityType;

    public String getSearchKey() {
        return "mid:" + mallID + ",inviteduid:" + invitedUID;
    }
}