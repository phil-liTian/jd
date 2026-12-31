package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.xingdong;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * 型动计划用户参与活动记录实体类
 * @author liuxiaoqing45
 * @date 2026-01-07
 */
@Document(collection = "THXingdongUserActivity")
public class XingdongUserActivity extends BaseMallIdEntity {

    /**
     * 活动ID
     */
    @Field("ActivityId")
    private long activityId;

    /**
     * 活动名称
     */
    @Field("ActivityName")
    private String activityName;

    /**
     * 用户ID
     */
    @Field("UserId")
    private long userId;

    /**
     * 用户名称
     */
    @Field("UserName")
    private String userName;

    /**
     * 用户手机号
     */
    @Field("UserPhone")
    private String userPhone;

    /**
     * 卡类型ID
     */
    @Field("CardTypeId")
    private long cardTypeId;

    /**
     * 卡类型名称
     */
    @Field("CardTypeName")
    private String cardTypeName;

    /**
     * 参与时间
     */
    @Field("JoinTime")
    private LocalDateTime joinTime;

    /**
     * 参与状态 1:已参与 2:已退出
     */
    @Field("JoinStatus")
    private int joinStatus;

    /**
     * 累计获得权益数量
     */
    @Field("TotalRightsCount")
    private int totalRightsCount;

    /**
     * 累计消耗积分
     */
    @Field("TotalConsumePoints")
    private long totalConsumePoints;

    /**
     * 首次参与时间
     */
    @Field("FirstJoinTime")
    private LocalDateTime firstJoinTime;

    /**
     * 最后参与时间
     */
    @Field("LastJoinTime")
    private LocalDateTime lastJoinTime;

    /**
     * 退出时间
     */
    @Field("ExitTime")
    private LocalDateTime exitTime;

    /**
     * 退出原因
     */
    @Field("ExitReason")
    private String exitReason;

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public String getActivityName() {
        return activityName;
    }

    public void setActivityName(String activityName) {
        this.activityName = activityName;
    }

    public long getUserId() {
        return userId;
    }

    public void setUserId(long userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getUserPhone() {
        return userPhone;
    }

    public void setUserPhone(String userPhone) {
        this.userPhone = userPhone;
    }

    public long getCardTypeId() {
        return cardTypeId;
    }

    public void setCardTypeId(long cardTypeId) {
        this.cardTypeId = cardTypeId;
    }

    public String getCardTypeName() {
        return cardTypeName;
    }

    public void setCardTypeName(String cardTypeName) {
        this.cardTypeName = cardTypeName;
    }

    public LocalDateTime getJoinTime() {
        return joinTime;
    }

    public void setJoinTime(LocalDateTime joinTime) {
        this.joinTime = joinTime;
    }

    public int getJoinStatus() {
        return joinStatus;
    }

    public void setJoinStatus(int joinStatus) {
        this.joinStatus = joinStatus;
    }

    public int getTotalRightsCount() {
        return totalRightsCount;
    }

    public void setTotalRightsCount(int totalRightsCount) {
        this.totalRightsCount = totalRightsCount;
    }

    public long getTotalConsumePoints() {
        return totalConsumePoints;
    }

    public void setTotalConsumePoints(long totalConsumePoints) {
        this.totalConsumePoints = totalConsumePoints;
    }

    public LocalDateTime getFirstJoinTime() {
        return firstJoinTime;
    }

    public void setFirstJoinTime(LocalDateTime firstJoinTime) {
        this.firstJoinTime = firstJoinTime;
    }

    public LocalDateTime getLastJoinTime() {
        return lastJoinTime;
    }

    public void setLastJoinTime(LocalDateTime lastJoinTime) {
        this.lastJoinTime = lastJoinTime;
    }

    public LocalDateTime getExitTime() {
        return exitTime;
    }

    public void setExitTime(LocalDateTime exitTime) {
        this.exitTime = exitTime;
    }

    public String getExitReason() {
        return exitReason;
    }

    public void setExitReason(String exitReason) {
        this.exitReason = exitReason;
    }
}