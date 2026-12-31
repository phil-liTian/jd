package com.jd.mallcoo.custom.contract.response.hjactivity;

import com.fasterxml.jackson.annotation.JsonFormat;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;

public class GetQueueInfoResponse extends FillQueueInfoResponse {

    @ApiModelProperty(value = "活动标题")
    private String activityTitle;

    @ApiModelProperty(value = "排队号码")
    private String signNo;

    @ApiModelProperty(value = "活动参与人数")
    private int number;

    //
    @ApiModelProperty(value = "总排队中人数")
    private long queueCount;

    @ApiModelProperty(value = "在我之前等位人数")
    private long waitCount;

    @ApiModelProperty(value = "等待时长(分钟)")
    private long waitTime;

    @ApiModelProperty(value = "排队须知")
    private String queueDes;

    @ApiModelProperty(value = "排队备注")
    private String remark;

    @ApiModelProperty(value = "超时过号时效")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
    private boolean enableNoShowPenalty;

    @ApiModelProperty(value = "累积多少个月内计算未入场")
    private int noShowPenaltyMoths;

    @ApiModelProperty(value = "未到场次数")
    private int noShowLimit; // 预约未到场取消预约资格的次数限制

    @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
    private int noShowPenaltyDurationMonths;

    @ApiModelProperty(value = "排队时间")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime queueTime;

    public LocalDateTime getQueueTime() {
        return queueTime;
    }

    public void setQueueTime(LocalDateTime queueTime) {
        this.queueTime = queueTime;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public int getNumber() {
        return number;
    }

    public void setNumber(int number) {
        this.number = number;
    }

    public String getActivityTitle() {
        return activityTitle;
    }

    public void setActivityTitle(String activityTitle) {
        this.activityTitle = activityTitle;
    }

    public String getSignNo() {
        return signNo;
    }

    public void setSignNo(String signNo) {
        this.signNo = signNo;
    }

    public long getQueueCount() {
        return queueCount;
    }

    public void setQueueCount(long queueCount) {
        this.queueCount = queueCount;
    }

    public long getWaitCount() {
        return waitCount;
    }

    public void setWaitCount(long waitCount) {
        this.waitCount = waitCount;
    }

    public long getWaitTime() {
        return waitTime;
    }

    public void setWaitTime(long waitTime) {
        this.waitTime = waitTime;
    }

    public String getQueueDes() {
        return queueDes;
    }

    public void setQueueDes(String queueDes) {
        this.queueDes = queueDes;
    }

    public int getCallAheadTime() {
        return callAheadTime;
    }

    public void setCallAheadTime(int callAheadTime) {
        this.callAheadTime = callAheadTime;
    }

    public boolean isEnableNoShowPenalty() {
        return enableNoShowPenalty;
    }

    public void setEnableNoShowPenalty(boolean enableNoShowPenalty) {
        this.enableNoShowPenalty = enableNoShowPenalty;
    }

    public int getNoShowPenaltyMoths() {
        return noShowPenaltyMoths;
    }

    public void setNoShowPenaltyMoths(int noShowPenaltyMoths) {
        this.noShowPenaltyMoths = noShowPenaltyMoths;
    }

    public int getNoShowLimit() {
        return noShowLimit;
    }

    public void setNoShowLimit(int noShowLimit) {
        this.noShowLimit = noShowLimit;
    }

    public int getNoShowPenaltyDurationMonths() {
        return noShowPenaltyDurationMonths;
    }

    public void setNoShowPenaltyDurationMonths(int noShowPenaltyDurationMonths) {
        this.noShowPenaltyDurationMonths = noShowPenaltyDurationMonths;
    }
}
