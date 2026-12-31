package com.jd.mallcoo.custom.mp.contract.response.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class GetQueueInfoResponse extends FillQueueInfoResponse {

    @ApiModelProperty(value = "活动标题")
    private String title;

    @ApiModelProperty(value = "排队号码")
    private String signNo;

    @ApiModelProperty(value = "排队中人数")
    private long queueCount;

    @ApiModelProperty(value = "等位人数")
    private long waitCount;

    @ApiModelProperty(value = "等待时长(分钟)")
    private long waitTime;

    @ApiModelProperty(value = "排队须知")
    private String queueDes;

    /**
     * 超时过号时效
     */
    @ApiModelProperty(value = "超时过号时效")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    /**
     * 是否开启排队未入场惩罚的开关
     */
    @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
    private boolean enableNoShowPenalty;

    /**
     * 累积多少个月内计算未入场
     */
    @ApiModelProperty(value = "累积多少个月内计算未入场")
    private int noShowPenaltyMoths;

    /**
     * 未到场次数
     */
    @ApiModelProperty(value = "未到场次数")
    private int noShowLimit; // 预约未到场取消预约资格的次数限制

    /**
     * 频繁预约未到场禁止取号的月数
     */
    @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
    private int noShowPenaltyDurationMonths;


    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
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
