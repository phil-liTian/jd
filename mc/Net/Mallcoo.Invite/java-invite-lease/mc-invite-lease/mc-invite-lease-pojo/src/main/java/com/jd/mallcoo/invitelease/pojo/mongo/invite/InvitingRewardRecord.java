package com.jd.mallcoo.invitelease.pojo.mongo.invite;

import com.jd.mallcoo.invitelease.pojo.mongo.base.AutoIncId;
import com.jd.mallcoo.invitelease.pojo.mongo.base.BaseEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 邀请奖励记录
 * @author mallcoo
 */
@Document(collection = "InvitingRewardRecord")
public class InvitingRewardRecord extends BaseEntity {

    @Field("MallID")
    private Long mallId;

    public Long getMallId() {
        return mallId;
    }

    public void setMallId(Long mallId) {
        this.mallId = mallId;
    }

    /**
     * 用户ID
     */
    @Field("UID")
    private Long uid;

    /**
     * 邀请活动ID
     */
    @Field("ActivityID")
    private Long activityId;

    /**
     * 邀请编号
     */
    @Field("InviteNo")
    private String inviteNo;

    /**
     * 是否是被邀请人奖励记录
     */
    @Field("IsBeInviteRecord")
    private Boolean isBeInviteRecord;

    /**
     * 奖励类型
     */
    @Field("Type")
    private Integer type;

    /**
     * 数量
     */
    @Field("Count")
    private Integer count;

    /**
     * ItemID
     */
    @Field("ItemID")
    private Long itemId;

    /**
     * 奖励积分数
     */
    @Field("RewardBonus")
    private Integer rewardBonus;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 规则ID
     */
    @Field("RuleID")
    private Long ruleId;

    /**
     * 券投放ID
     */
    @Field("PutID")
    private Long putId;

    /**
     * 券码
     */
    @Field("VCode")
    private String vCode;

    /**
     * 启用时间
     */
    @Field("EnableTime")
    private LocalDateTime enableTime;

    /**
     * 过期时间
     */
    @Field("ExpiredTime")
    private LocalDateTime expiredTime;

    /**
     * 发放奖励时间
     */
    @Field("RewardTime")
    private LocalDateTime rewardTime;

    /**
     * 游戏机会地址
     */
    @Field("Url")
    private String url;

    // Getters and Setters
    public Long getUid() {
        return uid;
    }

    public void setUid(Long uid) {
        this.uid = uid;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getInviteNo() {
        return inviteNo;
    }

    public void setInviteNo(String inviteNo) {
        this.inviteNo = inviteNo;
    }

    public Boolean getIsBeInviteRecord() {
        return isBeInviteRecord;
    }

    public void setIsBeInviteRecord(Boolean isBeInviteRecord) {
        this.isBeInviteRecord = isBeInviteRecord;
    }

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public Integer getCount() {
        return count;
    }

    public void setCount(Integer count) {
        this.count = count;
    }

    public Long getItemId() {
        return itemId;
    }

    public void setItemId(Long itemId) {
        this.itemId = itemId;
    }

    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getRuleId() {
        return ruleId;
    }

    public void setRuleId(Long ruleId) {
        this.ruleId = ruleId;
    }

    public Long getPutId() {
        return putId;
    }

    public void setPutId(Long putId) {
        this.putId = putId;
    }

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public LocalDateTime getEnableTime() {
        return enableTime;
    }

    public void setEnableTime(LocalDateTime enableTime) {
        this.enableTime = enableTime;
    }

    public LocalDateTime getExpiredTime() {
        return expiredTime;
    }

    public void setExpiredTime(LocalDateTime expiredTime) {
        this.expiredTime = expiredTime;
    }

    public LocalDateTime getRewardTime() {
        return rewardTime;
    }

    public void setRewardTime(LocalDateTime rewardTime) {
        this.rewardTime = rewardTime;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}