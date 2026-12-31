package com.jd.mallcoo.custom.pojo.mongo.custom.dfxtd;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 *  东方新天地 定制邀新 配置
 */
@Document(collection = "DFXTDInviteActivity")
public class DFXTDInviteActivity extends BaseMallIdEntity {

    /**
     * 时间戳 + NextCode
     */
    @Field("ActivityNo")
    private String activityNo;

    /**
     * 活动名称
     */
    @Field(value = "Title")
    private String title;

    /**
     * 副标题
     */
    @Field(value = "SubTitle")
    private String subTitle;

    /**
     * 活动时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 活动时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;

    /**
     * 目标卡级
     */
    @Field("CardTypeID")
    private Integer cardTypeID;
    @Field("CardLevel")
    private Integer cardLevel;
    @Field("CardTitle")
    private String cardTitle;

    /**
     * 限购人数 0;不限制
     * 活动限制参与人数
     */
    @Field(value = "LimitCount")
    private Integer limitCount;

    /**
     * 参与人数
     */
    @Field(value = "JoinCount")
    private Integer joinCount;

    /**
     * 详情图片地址
     */
    @Field(value = "DetailImage")
    private String detailImage;

    /**
     * 活动规则
     */
    @Field(value = "ActivityRules")
    private String activityRules;

    //region 赠送
    /**
     * 购卡送积分
     */
    @Field(value = "HasRewardPoint")
    private boolean hasRewardPoint;

    /**
     * 奖励积分值
     */
    @Field(value = "RewardBonus")
    private Integer rewardBonus;

    /**
     * 购卡送券
     */
    @Field(value = "HasRewardCoupon")
    private boolean hasRewardCoupon;

    /**
     * 赠送多种券配置 - 投放渠道
     */
    @Field(value = "RewardCouponInfoList")
    private List<CouponInfoModel> rewardCouponInfoList;

    //endregion

    /**
     * 是否保级
     */
    @Field(value = "HasProtection")
    private boolean hasProtection;

    /**
     * 卡状态
     * 1：上架
     * 2：下架
     */
    @Field(value = "Status")
    private Integer status;


    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public Integer getCardTypeID() {
        return cardTypeID;
    }

    public void setCardTypeID(Integer cardTypeID) {
        this.cardTypeID = cardTypeID;
    }

    public Integer getCardLevel() {
        return cardLevel;
    }

    public void setCardLevel(Integer cardLevel) {
        this.cardLevel = cardLevel;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public Integer getLimitCount() {
        return limitCount;
    }

    public void setLimitCount(Integer limitCount) {
        this.limitCount = limitCount;
    }

    public Integer getJoinCount() {
        return joinCount;
    }

    public void setJoinCount(Integer joinCount) {
        this.joinCount = joinCount;
    }

    public String getDetailImage() {
        return detailImage;
    }

    public void setDetailImage(String detailImage) {
        this.detailImage = detailImage;
    }

    public String getActivityRules() {
        return activityRules;
    }

    public void setActivityRules(String activityRules) {
        this.activityRules = activityRules;
    }

    public boolean isHasRewardPoint() {
        return hasRewardPoint;
    }

    public void setHasRewardPoint(boolean hasRewardPoint) {
        this.hasRewardPoint = hasRewardPoint;
    }

    public Integer getRewardBonus() {
        return rewardBonus;
    }

    public void setRewardBonus(Integer rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public boolean isHasRewardCoupon() {
        return hasRewardCoupon;
    }

    public void setHasRewardCoupon(boolean hasRewardCoupon) {
        this.hasRewardCoupon = hasRewardCoupon;
    }

    public List<CouponInfoModel> getRewardCouponInfoList() {
        return rewardCouponInfoList;
    }

    public void setRewardCouponInfoList(List<CouponInfoModel> rewardCouponInfoList) {
        this.rewardCouponInfoList = rewardCouponInfoList;
    }

    public boolean isHasProtection() {
        return hasProtection;
    }

    public void setHasProtection(boolean hasProtection) {
        this.hasProtection = hasProtection;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
