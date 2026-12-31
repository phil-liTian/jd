package com.jd.mallcoo.custom.contract.dto.gh;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2024-08-12
 */
public class OwnerInviteDto {
    /**
     * 被邀请人ID
     */
    @JsonProperty("BeInviteUserId")
    @ApiModelProperty(value = "被邀请人ID")
    private  long beInviteUserId;

    /**
     * 被邀请人头像
     */
    @JsonProperty("BeInviteAvatar")
    @ApiModelProperty(value = "被邀请人头像")
    private  String beInviteAvatar;

    /**
     * 被邀请人昵称
     */
    @JsonProperty("BeInviteNickName")
    @ApiModelProperty(value = "被邀请人昵称")
    private  String beInviteNickName;

    public long getBeInviteUserId() {
        return beInviteUserId;
    }

    public void setBeInviteUserId(long beInviteUserId) {
        this.beInviteUserId = beInviteUserId;
    }

    public String getBeInviteAvatar() {
        return beInviteAvatar;
    }

    public void setBeInviteAvatar(String beInviteAvatar) {
        this.beInviteAvatar = beInviteAvatar;
    }

    public String getBeInviteNickName() {
        return beInviteNickName;
    }

    public void setBeInviteNickName(String beInviteNickName) {
        this.beInviteNickName = beInviteNickName;
    }
}
