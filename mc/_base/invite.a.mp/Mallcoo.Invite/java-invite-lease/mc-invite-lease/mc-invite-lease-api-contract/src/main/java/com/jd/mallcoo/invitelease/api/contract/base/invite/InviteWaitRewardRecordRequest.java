package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "邀请待奖励记录请求")
public class InviteWaitRewardRecordRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("UID")
    @Schema(description = "用户ID")
    private Long uID;

    @JsonProperty("InviteUID")
    @Schema(description = "邀请用户ID")
    private Long inviteUID;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID;
    }
}