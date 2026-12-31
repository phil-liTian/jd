package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 邀请日志(辅助记录)
 * @author mallcoo
 */
@Document(collection = "InvitingLog")
public class InvitingLog extends BaseEntity {

    @Field("MallID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    /**
     * 邀请活动ID
     */
    @Field("ActivityID")
    private Long activityId;

    /**
     * 邀请活动名称
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 邀请时间
     */
    @Field("InviteTime")
    private LocalDateTime inviteTime;


    /**
     * 邀请人ID
     */
    @Field("InviteUID")
    private Long inviteUID;

    /**
     * 邀请人手机号
     */
    @Field("InviteMobile")
    private String inviteMobile;

    /**
     * 被邀请人ID
     */
    @Field("BeInviteUID")
    private Long beInviteUID;

    /**
     * 被邀请人手机号
     */
    @Field("BeInviteMobile")
    private String beInviteMobile;

    /**
     * 日志
     */
    @Field("Msg")
    private String msg;

    // Getters and Setters

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public LocalDateTime getInviteTime() {
        return inviteTime;
    }

    public void setInviteTime(LocalDateTime inviteTime) {
        this.inviteTime = inviteTime;
    }


    public Long getInviteUID() {
        return inviteUID;
    }

    public void setInviteUID(Long inviteUID) {
        this.inviteUID = inviteUID;
    }

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public Long getBeInviteUID() {
        return beInviteUID;
    }

    public void setBeInviteUID(Long beInviteUID) {
        this.beInviteUID = beInviteUID;
    }

    public String getBeInviteMobile() {
        return beInviteMobile;
    }

    public void setBeInviteMobile(String beInviteMobile) {
        this.beInviteMobile = beInviteMobile;
    }

    public String getMsg() {
        return msg;
    }

    public void setMsg(String msg) {
        this.msg = msg;
    }
}