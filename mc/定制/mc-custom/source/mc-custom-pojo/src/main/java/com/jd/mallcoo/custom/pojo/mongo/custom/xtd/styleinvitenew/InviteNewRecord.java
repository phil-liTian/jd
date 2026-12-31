package com.jd.mallcoo.custom.pojo.mongo.custom.xtd.styleinvitenew;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-11-11
 */
@Document(collection = "XTDInviteNewRecord")
public class InviteNewRecord extends BaseIDEntity {
    /**
     *分享的唯一Id(用于分享，不规则，无法调整)
     */
    @Field(value = "RecordNo")
    private String  recordNo;
    /**
     * 活动ID
     */
    @Field(value = "ActivityId")
    private long activityId;
    /**
     *
     */
    @Field(value = "ActivityCouponId")
    private long activityCouponId;
    //region 分享人信息
    /**
     * 分享人用户ID
     * 如果自领取则则为0
     */
    @Field(value = "SharerId")
    private long sharerId;

    /**
     * 分享人手机号
     * 如果自领取则为空
     */
    @Field(value = "SharerMobile")
    private String sharerMobile;
    /**
     * 分享人手机号
     * 如果自领取则为空
     */
    @Field(value = "SharerCardNo")
    private String sharerCardNo;
    /**
     * 分享人昵称
     */
    @Field(value = "SharerNickName")
    private String sharerNickName;

    /**
     * 分享人头像
     */
    @Field(value = "SharerAvatar")
    private String sharerAvatar;
    //endregion
    //region 领取人
    /**
     * 领取人ID
     */
    @Field(value = "ReceiverId")
    private long receiverId;
    /**
     * 领取人手机号
     * 如果自领取则为空
     */
    @Field(value = "ReceiverMobile")
    private String receiverMobile;
    /**
     * 领取人手机号
     * 如果自领取则为空
     */
    @Field(value = "ReceiverCardNo")
    private String receiverCardNo;
    /**
     * 领取人昵称
     */
    @Field(value = "ReceiverNickName")
    private String receiverNickName;
    /**
     * 领取时间
     */
    @Field(value = "ReceiveTime")
    private LocalDateTime receiveTime;
    /**
     * 领取人头像
     */
    @Field(value = "ReceiverAvatar")
    private String receiverAvatar;
    //endregion
    //region 券相关
    /**
     * 券
     */
    @Field(value = "CouponName")
    private String couponName;
    /**
     * 券副标题
     */
    @Field(value = "CouponSubtitle")
    private String couponSubtitle;
    /**
     * 券投放ID
     */
    @Field(value = "PutID")
    private long putID;
    /**
     * 券编码
     */
    @Field(value = "RuleID")
    private long ruleID;
    //endregion
    //region 状态
    /**
     * 领取状态
     * 1：正常
     * 0：待领取
     * -1：领取失败
     * -2：草稿
     */
    @Field(value = "ReceiverStatus")
    private int receiverStatus;
    /**
     * 领取备注
     */
    @Field(value = "ReceiverRemarks")
    private String receiverRemarks;
    /**
     * 是否已使用
     */
    @Field(value = "HasUse")
    private boolean hasUse;
    /**
     * 使用时间
     */
    @Field(value = "UseTime")
    private LocalDateTime useTime;
    //endregion
    /**
     * 领取奖励ID
     * 没奖励则为空
     */
    @Field(value = "ReceiveRewardId")
    private long receiveRewardId;
    /**
     * 核销奖励ID
     * 没奖励则为空
     */
    @Field(value = "WriteOffRewardId")
    private long writeOffRewardId;

    /**
     *券码
     */
    @Field(value = "VCode")
    private String vCode;

    public String getvCode() {
        return vCode;
    }

    public void setvCode(String vCode) {
        this.vCode = vCode;
    }

    public String getSharerAvatar() {
        return sharerAvatar;
    }

    public void setSharerAvatar(String sharerAvatar) {
        this.sharerAvatar = sharerAvatar;
    }

    public String getReceiverAvatar() {
        return receiverAvatar;
    }

    public void setReceiverAvatar(String receiverAvatar) {
        this.receiverAvatar = receiverAvatar;
    }

    public long getReceiveRewardId() {
        return receiveRewardId;
    }

    public void setReceiveRewardId(long receiveRewardId) {
        this.receiveRewardId = receiveRewardId;
    }

    public long getWriteOffRewardId() {
        return writeOffRewardId;
    }

    public void setWriteOffRewardId(long writeOffRewardId) {
        this.writeOffRewardId = writeOffRewardId;
    }

    public LocalDateTime getReceiveTime() {
        return receiveTime;
    }

    public void setReceiveTime(LocalDateTime receiveTime) {
        this.receiveTime = receiveTime;
    }

    public LocalDateTime getUseTime() {
        return useTime;
    }

    public void setUseTime(LocalDateTime useTime) {
        this.useTime = useTime;
    }

    public String getSharerNickName() {
        return sharerNickName;
    }

    public void setSharerNickName(String sharerNickName) {
        this.sharerNickName = sharerNickName;
    }

    public String getReceiverNickName() {
        return receiverNickName;
    }

    public void setReceiverNickName(String receiverNickName) {
        this.receiverNickName = receiverNickName;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getActivityId() {
        return activityId;
    }

    public void setActivityId(long activityId) {
        this.activityId = activityId;
    }

    public long getActivityCouponId() {
        return activityCouponId;
    }

    public void setActivityCouponId(long activityCouponId) {
        this.activityCouponId = activityCouponId;
    }

    public long getSharerId() {
        return sharerId;
    }

    public void setSharerId(long sharerId) {
        this.sharerId = sharerId;
    }

    public String getSharerMobile() {
        return sharerMobile;
    }

    public void setSharerMobile(String sharerMobile) {
        this.sharerMobile = sharerMobile;
    }

    public String getSharerCardNo() {
        return sharerCardNo;
    }

    public void setSharerCardNo(String sharerCardNo) {
        this.sharerCardNo = sharerCardNo;
    }

    public long getReceiverId() {
        return receiverId;
    }

    public void setReceiverId(long receiverId) {
        this.receiverId = receiverId;
    }

    public String getReceiverMobile() {
        return receiverMobile;
    }

    public void setReceiverMobile(String receiverMobile) {
        this.receiverMobile = receiverMobile;
    }

    public String getReceiverCardNo() {
        return receiverCardNo;
    }

    public void setReceiverCardNo(String receiverCardNo) {
        this.receiverCardNo = receiverCardNo;
    }

    public String getCouponName() {
        return couponName;
    }

    public void setCouponName(String couponName) {
        this.couponName = couponName;
    }

    public String getCouponSubtitle() {
        return couponSubtitle;
    }

    public void setCouponSubtitle(String couponSubtitle) {
        this.couponSubtitle = couponSubtitle;
    }

    public long getPutID() {
        return putID;
    }

    public void setPutID(long putID) {
        this.putID = putID;
    }

    public long getRuleID() {
        return ruleID;
    }

    public void setRuleID(long ruleID) {
        this.ruleID = ruleID;
    }

    public int getReceiverStatus() {
        return receiverStatus;
    }

    public void setReceiverStatus(int receiverStatus) {
        this.receiverStatus = receiverStatus;
    }

    public String getReceiverRemarks() {
        return receiverRemarks;
    }

    public void setReceiverRemarks(String receiverRemarks) {
        this.receiverRemarks = receiverRemarks;
    }

    public boolean isHasUse() {
        return hasUse;
    }

    public void setHasUse(boolean hasUse) {
        this.hasUse = hasUse;
    }
}

