package com.jd.mallcoo.custom.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-09
 */
public class AcceptInviteRequest extends BaseMallIDRequest {

    /**
     * 邀请人ID
     */
    @ApiModelProperty(value = "邀请人ID")
    @JsonProperty("InviteUserId")
    private  long inviteUserId;

    public long getInviteUserId() {
        return inviteUserId;
    }

    public void setInviteUserId(long inviteUserId) {
        this.inviteUserId = inviteUserId;
    }
}
