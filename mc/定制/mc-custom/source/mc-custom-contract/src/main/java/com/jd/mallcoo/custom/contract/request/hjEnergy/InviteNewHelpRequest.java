package com.jd.mallcoo.custom.contract.request.hjEnergy;

import com.jd.mallcoo.custom.contract.base.IdRequest;
import io.swagger.annotations.ApiModelProperty;

public class InviteNewHelpRequest extends IdRequest {

    @ApiModelProperty(value = "邀请人UID")
    private long inviteUID;

    public long getInviteUID() {
        return inviteUID;
    }

    public void setInviteUID(long inviteUID) {
        this.inviteUID = inviteUID;
    }
}
