package com.jd.mallcoo.custom.mp.contract.dto.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
public class  PunchInActivityDto extends BaseDto {
    /**
     * 名称
     */
    @ApiModelProperty(value = "名称")
    private String name;
    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remarks;
    /**
     * 线下地址
     */
    @ApiModelProperty(value = "线下地址")
    private String offlineAddress;
    /**
     * 展示开始时间
     */
    @ApiModelProperty(value = "展示开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime showStartTime;
    /**
     * 展示结束时间
     */
    @ApiModelProperty(value = "展示结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private  LocalDateTime showEndTime;
    /**
     * 有效期开始时间
     */
    @ApiModelProperty(value = "有效期开始时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    /**
     * 有效期结束时间
     */
    @ApiModelProperty(value = "有效期结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 距离限制（单位KM）
     */
    @ApiModelProperty(value = "距离限制（单位KM）")
    private double distanceLimit;
    /**
     * 权重
     */
    @ApiModelProperty(value = "权重")
    private  int rank;
    /**
     * 审核结束时间
     */
    @ApiModelProperty(value = "审核结束时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime auditCutOffTime;
    /**
     *超时未审自动通过
     */
    @ApiModelProperty(value = "超时未审自动通过")
    private  boolean expireAutomaticAudit;
    /**
     * 详情页图
     */
    @ApiModelProperty(value = "详情页图")
    private String picture;
    /**
     * 列表图
     */
    @ApiModelProperty(value = "列表图")
    private String thumbnail;
    /**
     * 介绍说明
     */
    @ApiModelProperty(value = "介绍说明")
    private String explain;
    /**
     * 是否奖励积分
     */
    @ApiModelProperty(value = "isRewardBonus")
    @JsonProperty("isRewardBonus")
    private boolean isRewardBonus ;

    /**
     * 奖励积分数
     */
    @ApiModelProperty(value = "rewardBonus")
    @JsonProperty("rewardBonus")
    private Long rewardBonus ;

    /**
     * 是否奖励券
     */
    @ApiModelProperty(value = "isRewardCoupon")
    @JsonProperty("isRewardCoupon")
    private boolean isRewardCoupon;

    /**
     * 奖励券列表
     */
    @ApiModelProperty(value = "couponRuleList")
    private List<PunchInActivityDto.PutInCouponDto> couponRuleList ;
    /**
     * 预打卡数量
     */
    private  Long estimatePunchInCount;
    /**
     * 打卡数量
     */
    private long punchInCount;
    /**
     *剩余预打卡数量
     */
    private Long remainEstimatePunchInCount;
    /**
     * 变更是数量
     */
    @ApiModelProperty(value = "变更是数量(减少用负数)")
    private  long modifyEstimatePunchInCount;
    /**
     * 状态
     * -2:已下架
     * -1:已结束
     * 0:未开始
     * 1:进行中
     * 默认上架
     */
    @ApiModelProperty(value = "-2:已下架；-1:已结束；0:未开始；1:进行中")
    private int status;

    /**
     * 投放券
     */
    public static  class  PutInCouponDto{
        /**
         * 券投放ID
         */
        @ApiModelProperty(value = "putID")
        private long putID ;

        /**
         * 券编码
         */
        @ApiModelProperty(value = "ruleID")
        private long ruleID ;

        /**
         * 券名称
         */
        @ApiModelProperty(value = "Name")
        private String Name ;

        /**
         * 库存
         */
        @ApiModelProperty(value = "storeCount")
        private int storeCount ;

        /**
         * 可用
         */
        @ApiModelProperty(value = "storeOverCount")
        private int storeOverCount ;

        /**
         * 投放量
         */
        @ApiModelProperty(value = "putInCount")
        private int putInCount ;
        /**
         * 原投放量
         */
        private  int metaPutInCount;

        /**
         * 剩余量
         */
        @ApiModelProperty(value = "remainCount")
        private int remainCount ;
        /**
         * 原投放量
         */
        private  int metaRemainCount;
        /**
         * 派发数量
         * 单次派发数量
         */
        @ApiModelProperty(value = "rewardCount")
        private int rewardCount ;

        /**
         * 有效期
         */
        @ApiModelProperty(value = "YXQ")
        private String YXQ;
        /**
         * 券类型
         */
        @ApiModelProperty(value = "typeName")
        private String typeName;
        /**
         * 券类型
         */
        @ApiModelProperty(value = "type")
        private Integer type;
        /**
         * 变更的数量  （减少）
         */
        @ApiModelProperty(value = "变更是数量(减少用负数)")
        private  int modifyRewardCount;

        public int getMetaRemainCount() {
            return remainCount;
        }

        public void setMetaRemainCount(int metaRemainCount) {
            this.metaRemainCount = metaRemainCount;
        }

        public int getMetaPutInCount() {
            return putInCount;
        }

        public void setMetaPutInCount(int metaPutInCount) {
            this.metaPutInCount = metaPutInCount;
        }

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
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

        public String getName() {
            return Name;
        }

        public void setName(String name) {
            Name = name;
        }

        public int getStoreCount() {
            return storeCount;
        }

        public void setStoreCount(int storeCount) {
            this.storeCount = storeCount;
        }

        public int getStoreOverCount() {
            return storeOverCount;
        }

        public void setStoreOverCount(int storeOverCount) {
            this.storeOverCount = storeOverCount;
        }

        public int getPutInCount() {
            return putInCount;
        }

        public void setPutInCount(int putInCount) {
            this.putInCount = putInCount;
        }

        public int getRemainCount() {
            return remainCount;
        }

        public void setRemainCount(int remainCount) {
            this.remainCount = remainCount;
        }

        public int getRewardCount() {
            return rewardCount;
        }

        public void setRewardCount(int rewardCount) {
            this.rewardCount = rewardCount;
        }

        public String getYXQ() {
            return YXQ;
        }

        public void setYXQ(String YXQ) {
            this.YXQ = YXQ;
        }

        public String getTypeName() {
            return typeName;
        }

        public void setTypeName(String typeName) {
            this.typeName = typeName;
        }

        public int getModifyRewardCount() {
            return modifyRewardCount;
        }

        public void setModifyRewardCount(int modifyRewardCount) {
            this.modifyRewardCount = modifyRewardCount;
        }
    }

    public String getOfflineAddress() {
        return offlineAddress;
    }

    public void setOfflineAddress(String offlineAddress) {
        this.offlineAddress = offlineAddress;
    }

    public int getStatus() {
        return status;
    }

    public void setStatus(int status) {
        this.status = status;
    }

    public Long getRemainEstimatePunchInCount() {
        if(!isRewardCoupon){
            return  null;
        }else{
           return estimatePunchInCount-punchInCount;
        }
    }

    public void setRemainEstimatePunchInCount(Long remainEstimatePunchInCount) {
        this.remainEstimatePunchInCount = remainEstimatePunchInCount;
    }

    public long getModifyEstimatePunchInCount() {
        return modifyEstimatePunchInCount;
    }

    public void setModifyEstimatePunchInCount(long modifyEstimatePunchInCount) {
        this.modifyEstimatePunchInCount = modifyEstimatePunchInCount;
    }

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }
    @JsonProperty("rewardBonus")
    public Long getRewardBonus() {
        return rewardBonus;
    }
    @JsonProperty("rewardBonus")
    public void setRewardBonus(Long rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    public Long getEstimatePunchInCount() {
        return estimatePunchInCount;
    }

    public void setEstimatePunchInCount(Long estimatePunchInCount) {
        this.estimatePunchInCount = estimatePunchInCount;
    }

    public long getPunchInCount() {
        return punchInCount;
    }

    public void setPunchInCount(long punchInCount) {
        this.punchInCount = punchInCount;
    }
    @JsonProperty("isRewardBonus")
    public boolean isRewardBonus() {
        return isRewardBonus;
    }
    @JsonProperty("isRewardBonus")
    public void setIsRewardBonus(boolean rewardBonus) {
        isRewardBonus = rewardBonus;
    }
    @JsonProperty("isRewardCoupon")
    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }
    @JsonProperty("isRewardCoupon")
    public void setIsRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public List<PunchInActivityDto.PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PunchInActivityDto.PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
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
}

