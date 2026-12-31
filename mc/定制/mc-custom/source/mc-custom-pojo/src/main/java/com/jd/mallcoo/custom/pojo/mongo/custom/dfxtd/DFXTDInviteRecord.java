package com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd;

import cn.hutool.core.date.DateTime;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 *  东方新天地 定制邀新 记录表
 */
@Document(collection = "DFXTDInviteRecord")
public class DFXTDInviteRecord extends BaseIDEntity {

    /**
     * 记录编号
     */
    @Field("RecordNo")
    private String recordNo;

    /**
     * 对应邀新活动ID DFXTDInviteActivity._id
     */
    @Field("ActivityID")
    private long activityID;
    @Field("ActivityNo")
    private String activityNo;
    @Field("ActivityTitle")
    private String activityTitle;


    /**
     * 用户信息
     */
    @Field("UserID")
    private long userID;
    @Field("Mobile")
    private String mobile;

    //region 当前会员等级
    @Field("CardTypeID")
    private Integer cardTypeID;
    @Field("CardLevel")
    private int cardLevel;
    @Field("CardTitle")
    private String cardTitle;
    //endregion

    //region 升级后会员等级
    @Field("CardTypeIdUP")
    private Integer cardTypeIdUP;
    @Field("CardLevelUP")
    private Integer cardLevelUP;
    @Field("CardTitleUP")
    private String cardTitleUP;
    //endregion

    /**
     * 记录类型： 1/升级  2/保级
     */
    @Field("Type")
    private Integer type;

    /**
     * MemberUPStatusEnum 枚举
     * 0 无意义
     * 1 执行成功
     * 2 升级失败
     * 3 保级失败
     * 4 失败
     */
    @Field("UPStatus")
    private Integer upStatus;

    //region 奖励信息
    /**
     * 奖励 状态 RewardStatusEnum
     *     None(0, "无奖励"),
     *
     *     Success(1, "奖励发放成功"),
     *
     *     Waiting(2, "待发放"),
     *
     *     Sending(3, "发放中"),
     *
     *     PartialSuccess(4, "部分发放成功"),
     *
     *     Fail(5, "发放失败"),
     */
    @Field(value = "RewardStatus")
    private Integer rewardStatus;
    //endregion


    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getRecordNo() {
        return recordNo;
    }

    public void setRecordNo(String recordNo) {
        this.recordNo = recordNo;
    }

    public long getActivityID() {
        return activityID;
    }

    public void setActivityID(long activityID) {
        this.activityID = activityID;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public long getUserID() {
        return userID;
    }

    public void setUserID(long userID) {
        this.userID = userID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public int getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(int cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getCardTypeIdUP() {
        return cardTypeIdUP;
    }

    public void setCardTypeIdUP(Integer cardTypeIdUP) {
        this.cardTypeIdUP = cardTypeIdUP;
    }

    public Integer getCardLevelUP() {
        return cardLevelUP;
    }

    public void setCardLevelUP(Integer cardLevelUP) {
        this.cardLevelUP = cardLevelUP;
    }

    public String getCardTitleUP() {
        return cardTitleUP;
    }

    public void setCardTitleUP(String cardTitleUP) {
        this.cardTitleUP = cardTitleUP;
    }

    public Integer getUpStatus() {
        return upStatus;
    }

    public void setUpStatus(Integer upStatus) {
        this.upStatus = upStatus;
    }

    public Integer getRewardStatus() {
        return rewardStatus;
    }

    public void setRewardStatus(Integer rewardStatus) {
        this.rewardStatus = rewardStatus;
    }
}
