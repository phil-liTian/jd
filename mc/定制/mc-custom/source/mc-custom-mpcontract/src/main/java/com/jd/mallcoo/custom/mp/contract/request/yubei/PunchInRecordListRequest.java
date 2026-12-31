package com.jd.mallcoo.custom.mp.contract.request.yubei;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.mallcoo.custom.mp.contract.base.BasePageRequest;
import org.springframework.format.annotation.DateTimeFormat;

import java.time.LocalDateTime;

/**
 * @author liuxiaoqing45
 * @date 2022-06-08
 */
public class PunchInRecordListRequest extends BasePageRequest {

    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime startTime;
    @DateTimeFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime endTime;
    /**
     * 活动Id
     */
    private Long activityId;
    /**
     * 活动名称
     */
    private String activityName;
    /**
     * 审核状态
     * -1:审核未通过
     * 0:待审核
     * 1:审核通过
     */
    private Integer status;

    /**
     * 发送积分状态
     * 1:成功
     * 0：不发
     * -1：失败
     * -2：超时
     */
    private Integer rewardBonusStatus;
    /**
     * 1:成功
     * 0：不发
     * -1：失败
     * -2：超时
     */
    private Integer rewardCouponStatus;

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

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public Integer getRewardBonusStatus() {
        return rewardBonusStatus;
    }

    public void setRewardBonusStatus(Integer rewardBonusStatus) {
        this.rewardBonusStatus = rewardBonusStatus;
    }

    public Integer getRewardCouponStatus() {
        return rewardCouponStatus;
    }

    public void setRewardCouponStatus(Integer rewardCouponStatus) {
        this.rewardCouponStatus = rewardCouponStatus;
    }
}
