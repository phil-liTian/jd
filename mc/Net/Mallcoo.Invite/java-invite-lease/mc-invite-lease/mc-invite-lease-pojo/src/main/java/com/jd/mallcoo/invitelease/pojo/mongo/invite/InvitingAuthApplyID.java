package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseStringEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 邀请授权记录
 * @author mallcoo
 */
@Document(collection = "InvitingAuthApplyID")
public class InvitingAuthApplyID extends BaseStringEntity {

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
     * 邀请人ID
     */
    @Field("InviteUID")
    private Long inviteUid;

    /**
     * 订阅授权的Id
     */
    @Field("AuthApplyId")
    private String authApplyId;

    // Getters and Setters

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public Long getInviteUid() {
        return inviteUid;
    }

    public void setInviteUid(Long inviteUid) {
        this.inviteUid = inviteUid;
    }

    public String getAuthApplyId() {
        return authApplyId;
    }

    public void setAuthApplyId(String authApplyId) {
        this.authApplyId = authApplyId;
    }

}