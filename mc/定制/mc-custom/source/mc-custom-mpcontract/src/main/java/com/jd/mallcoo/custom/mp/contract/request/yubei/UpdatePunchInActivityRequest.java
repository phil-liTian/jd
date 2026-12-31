package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.IdRequest;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-05-31
 */
@ApiModel(value ="编辑，新增活动" )
public class UpdatePunchInActivityRequest extends IdRequest {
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
    private List<PutInCouponDto> couponRuleList ;
    /**
     * 预打卡数量
     */
    private  int estimatePunchInCount;
    /**
     * 变更是数量
     */
    @ApiModelProperty(value = "变更是数量(减少用负数)")
    private  int modifyEstimatePunchInCount;
    /**
     * 打卡数量
     */
    private int punchInCount;
    /**
     * 是否变更券
     */
    private boolean isUpdateCoupon;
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
         * 剩余量
         */
        @ApiModelProperty(value = "remainCount")
        private int remainCount ;

        /**
         * 派发数量
         * 单次派发数量
         */
        @ApiModelProperty(value = "rewardCount")
        private int rewardCount ;
        /**
         * 变更的数量  （减少）
         */
        @ApiModelProperty(value = "变更是数量(减少用负数)")
        private  Integer modifyRewardCount;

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
         * 是否删除
         */
        @ApiModelProperty(value = "isDel")
        @JsonProperty("isDel")
        private Boolean isDel;

        public Boolean getDel() {
            if(isDel==null){
                return  false;
            }else{
                return  isDel;
            }
        }

        public void setDel(Boolean del) {
            isDel = del;
        }

        public Integer getModifyRewardCount() {
            return modifyRewardCount;
        }

        public void setModifyRewardCount(Integer modifyRewardCount) {
            this.modifyRewardCount = modifyRewardCount;
        }

        public String getTypeName() {
            return typeName;
        }

        public void setTypeName(String typeName) {
            this.typeName = typeName;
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
    }

    public String getOfflineAddress() {
        return offlineAddress;
    }

    public void setOfflineAddress(String offlineAddress) {
        this.offlineAddress = offlineAddress;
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

    public String getThumbnail() {
        return thumbnail;
    }

    public void setThumbnail(String thumbnail) {
        this.thumbnail = thumbnail;
    }

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }

    @JsonProperty("isRewardBonus")
    public boolean isRewardBonus() {
        return isRewardBonus;
    }
    @JsonProperty("isRewardBonus")
    public void setRewardBonus(boolean rewardBonus) {
        isRewardBonus = rewardBonus;
    }

    @JsonProperty("rewardBonus")
    public Long getRewardBonus() {
        return rewardBonus;
    }
    @JsonProperty("rewardBonus")
    public void setRewardBonus(Long rewardBonus) {
        this.rewardBonus = rewardBonus;
    }

    @JsonProperty("isRewardCoupon")
    public boolean isRewardCoupon() {
        return isRewardCoupon;
    }

    @JsonProperty("isRewardCoupon")
    public void setRewardCoupon(boolean rewardCoupon) {
        isRewardCoupon = rewardCoupon;
    }

    public List<PutInCouponDto> getCouponRuleList() {
        return couponRuleList;
    }

    public void setCouponRuleList(List<PutInCouponDto> couponRuleList) {
        this.couponRuleList = couponRuleList;
    }

    public int getEstimatePunchInCount() {
        return estimatePunchInCount;
    }

    public void setEstimatePunchInCount(int estimatePunchInCount) {
        this.estimatePunchInCount = estimatePunchInCount;
    }

    public int getModifyEstimatePunchInCount() {
        return modifyEstimatePunchInCount;
    }

    public void setModifyEstimatePunchInCount(int modifyEstimatePunchInCount) {
        this.modifyEstimatePunchInCount = modifyEstimatePunchInCount;
    }

    public int getPunchInCount() {
        return punchInCount;
    }

    public void setPunchInCount(int punchInCount) {
        this.punchInCount = punchInCount;
    }

    public boolean isUpdateCoupon() {
        return isUpdateCoupon;
    }

    public void setUpdateCoupon(boolean updateCoupon) {
        isUpdateCoupon = updateCoupon;
    }
}
