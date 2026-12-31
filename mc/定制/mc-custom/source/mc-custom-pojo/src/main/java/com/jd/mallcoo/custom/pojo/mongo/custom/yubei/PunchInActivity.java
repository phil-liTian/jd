package com.jd.mallcoo.custom.pojo.mongo.custom.yubei;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseMallIdEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@Document(collection = "YuBeiPunchInActivity")
public class PunchInActivity extends BaseMallIdEntity {

    /**
     * 名称
     */
    @Field(value = "Name")
    private String name;
    /**
     * 活动编号
     */
    @Field(value = "activityNo")
    private String activityNo;
    /**
     * 备注
     */
    @Field(value = "Remarks")
    private String remarks;
    /**
     * 展示开始时间
     */
    @Field(value = "ShowStartTime")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @Field(value = "ShowEndTime")
    private  LocalDateTime showEndTime;
    /**
     * 有效期开始时间
     */
    @Field(value = "StartTime")
    private LocalDateTime startTime;
    /**
     * 有效期结束时间
     */
    @Field(value = "EndTime")
    private LocalDateTime endTime;
    /**
     * 距离限制（单位KM）
     */
    @Field(value = "DistanceLimit")
    private double distanceLimit;
    /**
     * 权重
     */
    @Field(value = "Rank")
    private  int rank;
    /**
     * 审核结束时间
     */
    @Field(value = "AuditCutOffTime")
    private  LocalDateTime auditCutOffTime;
    /**
     *超时未审自动通过
     */
    @Field(value = "ExpireAutomaticAudit")
    private  boolean expireAutomaticAudit;
    /**
     * 列表图
     */
    @Field(value = "Thumbnail")
    private String thumbnail;
    /**
     * 活动图
     */
    @Field(value = "Picture")
    private String picture;
    /**
     * 介绍说明
     */
    @Field(value = "Explain")
    private String explain;
    /**
     * 状态
     * -2:已下架
     * -1:已结束
     * 0:未开始
     * 1:进行中
     * 默认上架
     */
    @Field(value = "Status")
    private int status;

    /**
     * 是否奖励积分
     */
    @Field(value = "IsRewardBonus")
    private boolean isRewardBonus ;

    /**
     * 奖励积分数
     */
    @Field(value = "RewardBonus")
    private Long rewardBonus ;

    /**
     * 是否奖励券
     */
    @Field(value = "IsRewardCoupon")
    private boolean isRewardCoupon;

    /**
     * 奖励券列表
     */
    @Field(value = "CouponRuleList")
    private List<PutInCoupon> couponRuleList ;
    //region 计算券
    /**
     * 预打卡数量
     */
    @Field(value = "EstimatePunchInCount")
    private  Integer estimatePunchInCount;
    /**
     * 打卡数量
     */
    @Field(value = "PunchInCount")
    private int punchInCount;
    //endregion
    /**
     * 总数量
     */
    @Field(value = "Count")
    private int count;
    /**
     * 有效打卡数量（即审核通过的数量）
     */
    @Field(value = "ValidCount")
    private int validCount;
    /**
     * 线下交易地址
     */
    @Field(value = "OfflineAddress")
    private String offlineAddress;

    public String getOfflineAddress() {
        return offlineAddress;
    }

    public void setOfflineAddress(String offlineAddress) {
        this.offlineAddress = offlineAddress;
    }

    public int getCount() {
        return count;
    }

    public void setCount(int count) {
        this.count = count;
    }

    public int getValidCount() {
        return validCount;
    }

    public void setValidCount(int validCount) {
        this.validCount = validCount;
    }

    public Integer getEstimatePunchInCount() {
        return estimatePunchInCount;
    }

    public void setEstimatePunchInCount(Integer estimatePunchInCount) {
        this.estimatePunchInCount = estimatePunchInCount;
    }

    public int getPunchInCount() {
        return punchInCount;
    }

    public void setPunchInCount(int punchInCount) {
        this.punchInCount = punchInCount;
    }

    public String getActivityNo() {
        return activityNo;
    }

    public void setActivityNo(String activityNo) {
        this.activityNo = activityNo;
    }

    /**
     * 投放券
     */
    public static  class  PutInCoupon{

        @Field(value = "Name")
        private String name;
        /**
         * 券投放ID
         */
        @Field(value = "putID")
        private long putID ;

        /**
         * 券编码
         */
        @Field(value = "ruleID")
        private long ruleID ;
        /**
         * 投放量
         */
        @Field(value = "putInCount")
        private int putInCount ;

        /**
         * 派发数量
         * 单次派发数量
         */
        @Field(value = "rewardCount")
        private int rewardCount ;

        public String getName() {
            return name;
        }

        public void setName(String name) {
            this.name = name;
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

        public int getPutInCount() {
            return putInCount;
        }

        public void setPutInCount(int putInCount) {
            this.putInCount = putInCount;
        }

        public int getRewardCount() {
            return rewardCount;
        }

        public void setRewardCount(int rewardCount) {
            this.rewardCount = rewardCount;
        }
    }
    @Field(value = "IsRewardBonus")
    public boolean isRewardBonus() {
        return isRewardBonus;
    }
    @Field(value = "IsRewardBonus")
    public void setIsRewardBonus(boolean isRewardBonus) {
        this.isRewardBonus = isRewardBonus;
    }
    @Field(value = "RewardBonus")
    public Long getRewardBonus() {
        return rewardBonus;
    }
    @Field(value = "RewardBonus")
    public void setRewardBonus(Long rewardBonus) {
        this.rewardBonus = rewardBonus;
    }
    @Field(value = "IsRewardCoupon")
    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }
    @Field(value = "IsRewardCoupon")
    public void setIsRewardCoupon(boolean isRewardCoupon) {
        this.isRewardCoupon = isRewardCoupon;
    }

    public List<PutInCoupon> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCoupon> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getRemarks() {
        return remarks;
    }

    public void setRemarks(String remarks) {
        this.remarks = remarks;
    }

    public LocalDateTime getShowStartTime() {
        return showStartTime;
    }

    public void setShowStartTime(LocalDateTime showStartTime) {
        this.showStartTime = showStartTime;
    }

    public LocalDateTime getShowEndTime() {
        return showEndTime;
    }

    public void setShowEndTime(LocalDateTime showEndTime) {
        this.showEndTime = showEndTime;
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

    public double getDistanceLimit() {
        return distanceLimit;
    }

    public void setDistanceLimit(double distanceLimit) {
        this.distanceLimit = distanceLimit;
    }

    public int getRank() {
        return rank;
    }

    public void setRank(int rank) {
        this.rank = rank;
    }

    public LocalDateTime getAuditCutOffTime() {
        return auditCutOffTime;
    }

    public void setAuditCutOffTime(LocalDateTime auditCutOffTime) {
        this.auditCutOffTime = auditCutOffTime;
    }

    public boolean isExpireAutomaticAudit() {
        return expireAutomaticAudit;
    }

    public void setExpireAutomaticAudit(boolean expireAutomaticAudit) {
        this.expireAutomaticAudit = expireAutomaticAudit;
    }

    public String getPicture() {
        return picture;
    }

    public void setPicture(String picture) {
        this.picture = picture;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }
}
