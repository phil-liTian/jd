package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseStringEntity;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 邀请奖励记录
 * @author mallcoo
 */
@Document(collection = "InvitingRewardLog")
public class InvitingRewardLog extends BaseStringEntity{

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
     * 邀请活动 奖励规则唯一编码（阶梯奖励所用）
     */
    @Field("InviteRewardRuleNo")
    private String inviteRewardRuleNo;

    /**
     * 邀请人ID
     */
    @Field("InviteUID")
    private Long inviteUid;

    /**
     * 邀请人手机号
     */
    @Field("InviteMobile")
    private String inviteMobile;

    /**
     * 邀请记录ID集合
     */
    @Field("RecordIDList")
    private List<Long> recordIdList;

    /**
     * 当前邀请数量
     */
    @Field("InviteCount")
    private Integer inviteCount;

    /**
     * 是否已奖励
     */
    @Field("IsReward")
    private Boolean isReward;

    /**
     * 奖励记录日志
     */
    @Field("RewardLogList")
    private List<RewardLog> rewardLogList;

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

    public String getInviteRewardRuleNo() {
        return inviteRewardRuleNo;
    }

    public void setInviteRewardRuleNo(String inviteRewardRuleNo) {
        this.inviteRewardRuleNo = inviteRewardRuleNo;
    }

    public Long getInviteUid() {
        return inviteUid;
    }

    public void setInviteUid(Long inviteUid) {
        this.inviteUid = inviteUid;
    }

    public String getInviteMobile() {
        return inviteMobile;
    }

    public void setInviteMobile(String inviteMobile) {
        this.inviteMobile = inviteMobile;
    }

    public List<Long> getRecordIdList() {
        return recordIdList;
    }

    public void setRecordIdList(List<Long> recordIdList) {
        this.recordIdList = recordIdList;
    }

    public Integer getInviteCount() {
        return inviteCount;
    }

    public void setInviteCount(Integer inviteCount) {
        this.inviteCount = inviteCount;
    }

    public Boolean getIsReward() {
        return isReward;
    }

    public void setIsReward(Boolean isReward) {
        this.isReward = isReward;
    }

    public List<RewardLog> getRewardLogList() {
        return rewardLogList;
    }

    public void setRewardLogList(List<RewardLog> rewardLogList) {
        this.rewardLogList = rewardLogList;
    }

}