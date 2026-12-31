package com.jd.mallcoo.custom.mp.contract.request.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-12
 */
public class InviteRecordRequest extends BasePageRequest {
    /**
     * 邀请人手机号
     */
    @JsonProperty("InviteMobile")
    @ApiModelProperty("邀请人手机号")
    private  String inviteMobile;

    /**
     * 被邀请人手机号
     */
    @JsonProperty("BeInviteMobile")
    @ApiModelProperty("被邀请人手机号")
    private  String beInviteMobile;

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public String getBeInviteMobile() {
        return beInviteMobile;
    }

    public void setBeInviteMobile(String beInviteMobile) {
        this.beInviteMobile = beInviteMobile;
    }
}
