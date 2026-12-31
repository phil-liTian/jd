package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

@Data
@Schema(description = "被邀请用户名称请求")
public class InvitedUserNameRequest {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("InvitedUID")
    @Schema(description = "被邀请用户ID")
    private Long invitedUID;

    public String getSearchKey() {
        return "mid:" + mallID + ",inviteduid:" + invitedUID;
    }
}