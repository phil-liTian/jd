package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 微信邀请成功
 */
@Data
@Schema(description = "微信邀请成功")
public class WeChatInvitSuccessRequest {
    /**
     * 商场id
     */
    @JsonProperty("MallID")
    @Schema(description = "商场id")
    private Long mallID;

    /**
     * 用户UID
     */
    @JsonProperty("UID")
    @Schema(description = "用户UID")
    private Long uID;

    /**
     * 邀请人UID
     */
    @JsonProperty("InvitedUID")
    @Schema(description = "邀请人UID")
    private Long invitedUID;

    public String getSearchKey() {
        return "mid:" + mallID + ",uid:" + uID + ",inviteid:" + invitedUID;
    }
}