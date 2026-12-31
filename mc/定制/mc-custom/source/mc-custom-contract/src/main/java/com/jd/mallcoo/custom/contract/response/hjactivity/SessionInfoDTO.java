package com.jd.mallcoo.custom.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

import java.time.LocalTime;

public class SessionInfoDTO {

    private long id;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    @ApiModelProperty(value = "场次编号")
    private String sessionNo;

    @ApiModelProperty(value = "关联活动ID")
    private Long activityId;

    /**
     * 场次时间，示例"10:00 - 11:00"
     */
    @ApiModelProperty(value = "场次时间")
    private String sessionTime;

    /**
     * 场次开始时间（只有时分秒）
     */
    @ApiModelProperty(value = "场次开始时间")
    private LocalTime startTime;

    /**
     * 场次结束时间（只有时分秒）
     */
    @ApiModelProperty(value = "场次结束时间")
    private LocalTime endTime;

    /**
     * 场次名额
     */
    @ApiModelProperty(value = "场次名额")
    private Integer totalQuota;

    /**
     * 场次剩余名额
     */
    @ApiModelProperty(value = "场次剩余名额")
    private Integer remainingQuota;

    /**
     * 场次类型
     * 1、workday:工作日
     * 2、holiday:节假日
     * 3、customDay:自定义日期
     */
    @ApiModelProperty(value = "场次类型")
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getSessionNo() {
        return sessionNo;
    }

    public void setSessionNo(String sessionNo) {
        this.sessionNo = sessionNo;
    }

    public Long getActivityId() {
        return activityId;
    }

    public void setActivityId(Long activityId) {
        this.activityId = activityId;
    }

    public String getSessionTime() {
        return sessionTime;
    }

    public void setSessionTime(String sessionTime) {
        this.sessionTime = sessionTime;
    }

    public LocalTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalTime startTime) {
        this.startTime = startTime;
    }

    public LocalTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalTime endTime) {
        this.endTime = endTime;
    }

    public Integer getTotalQuota() {
        return totalQuota;
    }

    public void setTotalQuota(Integer totalQuota) {
        this.totalQuota = totalQuota;
    }

    public Integer getRemainingQuota() {
        return remainingQuota;
    }

    public void setRemainingQuota(Integer remainingQuota) {
        this.remainingQuota = remainingQuota;
    }

}
