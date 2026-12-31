package com.jd.mallcoo.custom.pojo.mongo.custom.gh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2024-08-09
 */
@Document(collection = "GHOwnerInvite")
public class OwnerInvite extends BaseIDEntity {
    /**
     * 邀请人ID
     */
    @Field("inviteUserId")
    private  long inviteUserId;
    /**
     * 邀请人手机号
     */
    @Field("InviteMobile")
    private  String inviteMobile;

    /**
     * 被邀请人ID
     */
    @Field("BeInviteUserId")
    private  long beInviteUserId;

    /**
     * 被邀请人头像
     */
    @Field("BeInviteAvatar")
    private  String beInviteAvatar;

    /**
     * 被邀请人ID
     */
    @Field("BeInviteNickName")
    private  String beInviteNickName;
    /**
     * 被邀请人手机号
     */
    @Field("BeInviteMobile")
    private  String beInviteMobile;

    /**
     * 状态
     * 0: 邀请失败
     * 1：邀请成功
     */
    @Field("Status")
    private  Integer status;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public long getInviteUserId() {
        return inviteUserId;
    }

    public void setInviteUserId(long inviteUserId) {
        this.inviteUserId = inviteUserId;
    }

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public long getBeInviteUserId() {
        return beInviteUserId;
    }

    public void setBeInviteUserId(long beInviteUserId) {
        this.beInviteUserId = beInviteUserId;
    }

    public String getBeInviteMobile() {
        return beInviteMobile;
    }

    public void setBeInviteMobile(String beInviteMobile) {
        this.beInviteMobile = beInviteMobile;
    }
}
