package com.jd.mallcoo.custom.contract.dto.hjactivity;

import io.swagger.annotations.ApiModelProperty;

public class QueueSystemConfig {

    @ApiModelProperty(value = "排队须知")
    private String queueDes;

    @ApiModelProperty(value = "超时过号时效")
    private int callAheadTime; // 提前叫号时间，即顾客被叫到号后的等待时间（分钟）

    @ApiModelProperty(value = "是否允许员工线下代取号")
    private boolean allowOffline;

    @ApiModelProperty(value = "是否开启排队未入场惩罚的开关")
    private boolean enableNoShowPenalty;

    @ApiModelProperty(value = "累积多少个月内计算未入场")
    private int noShowPenaltyMoths;

    @ApiModelProperty(value = "未到场次数")
    private int noShowLimit; // 预约未到场取消预约资格的次数限制

    @ApiModelProperty(value = "频繁预约未到场禁止取号的月数")
    private int noShowPenaltyDurationMonths;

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

    public boolean isAllowOffline() {
        return allowOffline;
    }

    public void setAllowOffline(boolean allowOffline) {
        this.allowOffline = allowOffline;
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
